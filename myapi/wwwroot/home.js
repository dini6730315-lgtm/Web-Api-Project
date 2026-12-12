async function getRespone() {
    const postData =
    {
        Email: document.querySelector(".userName").value,
        FirstName: document.querySelector(".firstName").value,
        LastName: document.querySelector(".lastName").value,
        Password: document.querySelector(".password").value,
    };
    const responsePost = await fetch('api/users', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(postData)
    });
    if (!responsePost.ok)
        throw new Error(`error!! status: ${responsePost.status}`);

    const dataPost = await responsePost.json();
    console.log('POST data', dataPost);
    alert(JSON.stringify(dataPost));
}

const loginUser = async () => {

    const userlogin = {
        email: document.querySelector(".userNameLogin").value,
        password: document.querySelector(".passwordLogin").value
    }
    const responsePostLogin = await fetch('api/users/login', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userlogin)
    });

    if (!responsePostLogin.ok) {
        alert("wrong email or password");
        return;
    }

    const user = await responsePostLogin.json();
    sessionStorage.setItem('currentUser', user.id)
    alert(JSON.stringify(user))

}
const put = async () => {
    const id = sessionStorage.getItem('currentUser');
    if (!id) {
        alert("please log in first");
        return;
    }
    const postData =
    {
        Email: document.querySelector(".userName").value,
        Password: document.querySelector(".password").value,
        FirstName: document.querySelector(".firstName").value,
        LastName: document.querySelector(".lastName").value
    };

    const updateUser = await fetch(`api/users/${id}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(postData)
    });
    if (!updateUser.ok)
        throw new Error(`error!! status: ${updateUser.status}`);
    else
        alert("updates!")
}
const check = async () => {


    const checking = await fetch('api/users/check', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(document.querySelector(".password").value)
    });
    let strength = document.getElementById("file")


    strength.value = await checking.json();

    if (strength.value < 2) {
        alert("enter a new stronger password");
        document.querySelector(".password").value = "";
    }

}
