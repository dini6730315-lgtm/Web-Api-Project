using AutoMapper;

namespace Tests
{
    // Builds a real IMapper from the project's AutoMapper profile (Services/Mapper.cs).
    // The profile class is named Mapper in the global namespace, hence global::Mapper.
    internal static class TestMapper
    {
        public static MapperConfiguration CreateConfiguration() =>
            new MapperConfiguration(cfg => cfg.AddProfile<global::Mapper>());

        public static IMapper Create() => CreateConfiguration().CreateMapper();
    }
}
