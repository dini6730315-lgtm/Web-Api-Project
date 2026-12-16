#!/usr/bin/env node
// Claude Code hooks for this project. Wired up in .claude/settings.json.
// Usage: node .claude/hooks/hooks.js <mode>   (hook input JSON arrives on stdin)
//
// Modes:
//   session-start  SessionStart        Adds branch, changed files and project reminders to Claude's context.
//   guard-bash     PreToolUse Bash     Blocks shell access to secret files, destructive commands,
//                                      and commits that stage secret files or connection-string passwords.
//   guard-edit     PreToolUse Edit|Write  Blocks writing secret files or new secrets; asks before editing
//                                      myapi/Program.cs (Windows-1255); warns on scaffolded files.
//   sql-audit      PreToolUse mcp__sql__execute  Appends every database-changing statement to .claude/logs/sql-audit.log.
//   build-check    PostToolUse Edit|Write (async)  Builds the project of an edited .cs/.csproj file and
//                                      reports compile errors back to Claude.
//   restore-binobj PostToolUse Bash    Restores the committed bin/obj folders after dotnet build/test/run.
//   stop-tests     Stop                Runs `dotnet test` when C# files changed since the last passing run;
//                                      on failure, sends Claude back to fix them (once).

'use strict';
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');
const { spawnSync } = require('child_process');

const ROOT = path.resolve(process.env.CLAUDE_PROJECT_DIR || path.join(__dirname, '..', '..'));
const STATE_DIR = path.join(ROOT, '.claude', 'hook-state');
const LOG_DIR = path.join(ROOT, '.claude', 'logs');
const LOCK = path.join(STATE_DIR, 'dotnet.lock');
const BINOBJ = ['DTOs/bin', 'DTOs/obj', 'Entities/bin', 'Entities/obj', 'Repository/bin', 'Repository/obj',
  'Services/bin', 'Services/obj', 'myapi/bin', 'myapi/obj'];

// Files that hold secrets or user data. Never read, print or overwrite them from a hook-guarded tool.
const SECRET_NAME = /(^|[\\/\s"'=:(])(appsettings\.json|appsettings\.Production\.json|nlog\.config|file\.txt|\.mcp\.json|\.env(\.[\w-]+)?)(?=$|[\s"';|&)<>])/i;
// Shell segments that may name a secret file without exposing its content.
const SAFE_SEGMENT = /^\s*(git\s+(status|add|ls-files|check-ignore|rm\s+--cached|restore\s+--staged|commit)\b|git\s+diff\b.*--(stat|name-only|name-status)\b|git\s+log\b(?!.*\s-p\b)(?!.*--patch)|ls\b|dir\b|test\s+-[efs]\b|\[\s|Test-Path\b|echo\b)/i;
// Connection-string style secrets, and JSON/XML password values.
const SECRET_VALUE = [
  /\b(password|pwd)\s*=\s*(?!\s*[;"'])[^;"'\s<>{}$]{3,}/i,
  /"(smtp)?password"\s*:\s*"(?!\s*")[^"]{3,}"/i,
  /\bpassword\s*=\s*"(?!\$\{)[^"]{3,}"\s*(\/>|\s+\w+=)/i, // XML attribute, e.g. nlog smtpPassword="..."
];
const EXAMPLE_OK = /example|placeholder|your[-_]?password|\*{3,}|<password>/i;

function readInput() {
  try { return JSON.parse(fs.readFileSync(0, 'utf8') || '{}'); } catch { return {}; }
}
function out(obj) { process.stdout.write(JSON.stringify(obj)); }
function deny(reason) {
  out({ hookSpecificOutput: { hookEventName: 'PreToolUse', permissionDecision: 'deny', permissionDecisionReason: reason } });
  process.exit(0);
}
function ask(reason) {
  out({ hookSpecificOutput: { hookEventName: 'PreToolUse', permissionDecision: 'ask', permissionDecisionReason: reason } });
  process.exit(0);
}
function run(cmd, args, opts = {}) {
  return spawnSync(cmd, args, { cwd: ROOT, encoding: 'utf8', shell: false, windowsHide: true, maxBuffer: 64 * 1024 * 1024, ...opts });
}
function rel(p) { return path.relative(ROOT, path.resolve(ROOT, p || '')).split(path.sep).join('/'); }
// Put the committed bin/obj back and drop untracked build outputs inside them (never touches source folders).
function restoreBinObj() { run('git', ['checkout', '--', ...BINOBJ]); run('git', ['clean', '-fdq', '--', ...BINOBJ]); }
function ensureDir(d) { fs.mkdirSync(d, { recursive: true }); }

// Simple cross-process lock so builds and test runs don't fight over obj/ folders.
function acquireLock(waitMs) {
  ensureDir(STATE_DIR);
  const deadline = Date.now() + waitMs;
  for (;;) {
    try { fs.writeFileSync(LOCK, String(process.pid), { flag: 'wx' }); return true; } catch { /* held */ }
    try { if (Date.now() - fs.statSync(LOCK).mtimeMs > 10 * 60 * 1000) { fs.unlinkSync(LOCK); continue; } } catch { continue; }
    if (Date.now() >= deadline) return false;
    Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 500);
  }
}
function releaseLock() { try { fs.unlinkSync(LOCK); } catch { /* gone */ } }

function changedCsFiles() {
  const r = run('git', ['status', '--porcelain', '-uall']);
  return (r.stdout || '').split('\n')
    .map(l => l.slice(3).trim().replace(/^"|"$/g, ''))
    .map(p => (p.includes(' -> ') ? p.split(' -> ')[1] : p))
    .filter(p => /\.(cs|csproj|sln)$/i.test(p) && !/(^|\/)(bin|obj)\//i.test(p));
}

// ---------------------------------------------------------------- modes

function sessionStart() {
  const branch = (run('git', ['branch', '--show-current']).stdout || '').trim();
  const status = (run('git', ['status', '--short']).stdout || '').split('\n')
    .filter(l => l.trim() && !/(^|\/)(bin|obj)\//.test(l.slice(3))).slice(0, 25);
  const ctx = [
    `Branch: ${branch || '(detached)'}.`,
    status.length ? `Changed files (bin/obj omitted):\n${status.join('\n')}` : 'Working tree clean (bin/obj omitted).',
    'Hooks active (.claude/hooks/hooks.js): shell access to secret files is blocked; edits to .cs files are build-checked in the background; ' +
    'bin/obj are restored after dotnet commands; `dotnet test` runs when you finish if C# files changed.',
    'myapi/Program.cs is Windows-1255 encoded: change it only with byte-level ASCII replacements.',
  ];
  if (!fs.existsSync(path.join(ROOT, 'tools', 'SqlMcp', 'bin', 'Release')))
    ctx.push('tools/SqlMcp is not built yet: run `dotnet build tools/SqlMcp -c Release` before using the sql MCP tools.');
  out({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: ctx.join('\n') } });
}

function guardBash(input) {
  const cmd = String((input.tool_input || {}).command || '');
  const segments = cmd.split(/&&|\|\||;|\||\n/);

  for (const seg of segments) {
    if (SECRET_NAME.test(seg) && !SAFE_SEGMENT.test(seg))
      deny('Blocked by project hook: this command touches a file that holds secrets or user data ' +
        '(appsettings.json, nlog.config, file.txt, .mcp.json, .env). See .claude/rules/security.md. ' +
        'Ask the user to make the change or show the value themselves.');
  }

  const destructive = [
    [/\bgit\s+push\b.*(\s--force\b|\s-f\b|\s--force-with-lease\b|\s\+\S)/, 'force-push'],
    [/\bgit\s+(filter-repo|filter-branch)\b/, 'Git history rewrite'],
    [/\bgit\s+reset\s+--hard\b/, 'git reset --hard'],
    [/\bgit\s+clean\s+-\w*f/, 'git clean -f'],
    [/\bgit\s+checkout\s+(--\s+)?\.\s*$/, 'discarding all working-tree changes'],
    [/\brm\s+(-\w*r\w*|--recursive)\b/, 'recursive rm'],
    [/\bRemove-Item\b.*-Recurse\b/i, 'Remove-Item -Recurse'],
    [/\b(rd|rmdir)\s+\/s\b/i, 'rmdir /s'],
    [/\b(DROP\s+(TABLE|DATABASE)|TRUNCATE\s+TABLE)\b/i, 'dropping or truncating database objects'],
    [/\bdotnet\s+ef\s+database\s+drop\b/i, 'dropping the database'],
  ];
  for (const [re, what] of destructive)
    if (re.test(cmd)) deny(`Blocked by project hook: ${what} is not allowed without the user doing it themselves.`);

  if (/\bgit\s+commit\b/.test(cmd)) {
    const staged = (run('git', ['diff', '--cached', '--name-only']).stdout || '').split('\n').filter(Boolean);
    const bad = staged.filter(f => /(^|\/)(\.mcp\.json|\.env(\.[\w-]+)?|appsettings\.Production\.json|file\.txt)$/i.test(f));
    if (bad.length) deny(`Blocked by project hook: secret or user-data files are staged: ${bad.join(', ')}. Unstage them with \`git restore --staged <file>\`.`);
    const diff = run('git', ['diff', '--cached', '-U0', '--no-color']).stdout || '';
    let file = '';
    for (const line of diff.split('\n')) {
      if (line.startsWith('+++ ')) { file = line.slice(6); continue; }
      if (!line.startsWith('+') || EXAMPLE_OK.test(line)) continue;
      if (SECRET_VALUE.some(re => re.test(line)))
        deny(`Blocked by project hook: a staged line in ${file} looks like a password or connection-string secret. ` +
          'Move it to User Secrets or an environment variable (see .claude/rules/security.md). The value is not shown here.');
    }
  }
}

function guardEdit(input) {
  const ti = input.tool_input || {};
  const file = rel(ti.file_path);
  const base = path.basename(file);
  const text = String(ti.content ?? ti.new_string ?? '');

  if (/^(appsettings\.json|appsettings\.Production\.json|nlog\.config|file\.txt|\.mcp\.json|\.env(\.[\w-]+)?)$/i.test(base) && !file.startsWith('..'))
    deny(`Blocked by project hook: ${file} holds secrets or user data and is edited by the user only. Tell the user exactly what to change.`);

  if (!EXAMPLE_OK.test(text) && SECRET_VALUE.some(re => re.test(text)))
    deny('Blocked by project hook: the new text looks like it contains a password or connection-string secret. ' +
      'Use User Secrets / environment variables, or an obvious placeholder such as "Example-Password-123".');

  if (file === 'myapi/Program.cs') {
    if (input.tool_name === 'Write') deny('Blocked by project hook: myapi/Program.cs is Windows-1255 encoded; rewriting it with Write would corrupt the Hebrew text. Use a byte-level ASCII replacement.');
    ask('myapi/Program.cs is Windows-1255 encoded. The Edit tool may re-encode the file and damage its Hebrew comments. Approve only if the change is ASCII-only and you accept the risk.');
  }

  const scaffolded = /^Entities\/(?!Login\.cs$)[^/]+\.cs$/i.test(file) || /^Repository\/MyDataBaseContext\.cs$/i.test(file);
  if (scaffolded)
    out({ hookSpecificOutput: { hookEventName: 'PreToolUse', additionalContext:
      `${file} is generated by EF Core Power Tools (database-first). Re-scaffolding overwrites hand edits; prefer a schema change plus re-scaffold, and note any manual edit under "Known issues" in CLAUDE.md.` } });
}

function sqlAudit(input) {
  ensureDir(LOG_DIR);
  const ti = input.tool_input || {};
  const stmt = ti.sql ?? ti.statement ?? ti.query ?? JSON.stringify(ti);
  fs.appendFileSync(path.join(LOG_DIR, 'sql-audit.log'), `-- ${new Date().toISOString()} session ${input.session_id || '?'}\n${stmt}\n\n`);
}

function buildCheck(input) {
  const file = rel((input.tool_input || {}).file_path || (input.tool_response || {}).filePath);
  if (!/\.(cs|csproj)$/i.test(file) || file.startsWith('..') || /(^|\/)(bin|obj)\//i.test(file)) return;

  let dir = path.dirname(path.resolve(ROOT, file)), proj = null;
  while (!path.relative(ROOT, dir).startsWith('..')) {
    const found = fs.readdirSync(dir).find(f => f.endsWith('.csproj'));
    if (found) { proj = path.join(dir, found); break; }
    const up = path.dirname(dir); if (up === dir) break; dir = up;
  }
  if (!proj) return;
  if (!acquireLock(0)) return; // another build or test run is in progress; it will catch errors too

  try {
    const r = run('dotnet', ['build', proj, '-nologo', '-v', 'q', '-clp:NoSummary;ErrorsOnly']);
    const errors = [...new Set(((r.stdout || '') + (r.stderr || '')).split('\n').filter(l => /error\s+[A-Z]+\d+/.test(l)).map(l => l.trim()))];
    if (r.status !== 0) {
      process.stderr.write(`Build of ${rel(proj)} failed after editing ${file}:\n${(errors.length ? errors : [(r.stdout || r.stderr || '').slice(-3000)]).slice(0, 20).join('\n')}\n`);
      process.exitCode = 2;
    }
  } finally {
    restoreBinObj();
    releaseLock();
  }
}

function restoreAfterDotnet(input) {
  const ti = input.tool_input || {};
  const cmd = String(ti.command || '');
  if (ti.run_in_background || !/\bdotnet\s+(build|test|run|publish|clean)\b/.test(cmd)) return;
  const dirty = (run('git', ['status', '--porcelain', '-uall', '--', ...BINOBJ]).stdout || '').trim();
  if (dirty) restoreBinObj();
}

function stopTests(input) {
  if (input.stop_hook_active) return; // already sent Claude back once; don't loop
  const files = changedCsFiles();
  if (!files.length) return;

  const h = crypto.createHash('sha1');
  for (const f of files.sort()) { h.update(f); try { h.update(fs.readFileSync(path.join(ROOT, f))); } catch { h.update('<deleted>'); } }
  const fp = h.digest('hex');
  const passFile = path.join(STATE_DIR, 'last-passing-tests.txt');
  try { if (fs.readFileSync(passFile, 'utf8').trim() === fp) return; } catch { /* first run */ }

  if (!acquireLock(120000)) return;
  let r;
  try { r = run('dotnet', ['test', 'myapi.sln', '-nologo', '-v', 'q', '--logger', 'console;verbosity=normal']); }
  finally { restoreBinObj(); releaseLock(); }

  const output = (r.stdout || '') + (r.stderr || '');
  if (r.status === 0) {
    ensureDir(STATE_DIR); fs.writeFileSync(passFile, fp);
    const summary = output.split('\n').filter(l => /Passed!|Failed!|total:/i.test(l)).map(l => l.trim()).join(' | ');
    out({ systemMessage: `dotnet test passed${summary ? ': ' + summary : ''}` });
    return;
  }
  const lines = output.split('\n').filter(l => /error\s+[A-Z]+\d+|^\s*Failed\b|Failed!|Assert|Expected|Actual|Error Message/i.test(l) && !/^\s*Passed\s/.test(l)).map(l => l.trim());
  out({ decision: 'block', reason: `dotnet test failed after your C# changes (${files.length} changed file(s)). Fix the failures, or tell the user why they are expected:\n${(lines.length ? lines : [output.slice(-3000)]).slice(0, 40).join('\n')}` });
}

// ---------------------------------------------------------------- main

const handlers = {
  'session-start': sessionStart, 'guard-bash': guardBash, 'guard-edit': guardEdit, 'sql-audit': sqlAudit,
  'build-check': buildCheck, 'restore-binobj': restoreAfterDotnet, 'stop-tests': stopTests,
};
const mode = process.argv[2];
if (!handlers[mode]) { process.stderr.write(`hooks.js: unknown mode "${mode}"\n`); process.exit(1); }
handlers[mode](readInput());
