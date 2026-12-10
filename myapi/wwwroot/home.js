 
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
            'Content-Type': 'application / json'
        },
        body:JSON.stringify(postData)
    });
    const dataPost = await responsePost.json();
    console.log('POST data', dataPost);
    
    if (!responsePost.ok)
        throw new Error(`error!! status: ${responsePost.status}`);
    
    alert(dataPost);
}

const loginUser = async () => {
  
    const userlogin = {
        email: document.querySelector(".userNameLogin").value,
        password: document.querySelector(".passwordLogin").value
    }
    console.log(userlogin);
    console.log(JSON.stringify(userlogin));
         const responsePostLogin = await fetch('api/users/login', {
             method: 'POST',
             headers: {
                 'Content-Type': 'application/json'
             },
             body: JSON.stringify(userlogin)
         });
       
      
        
    const user = await responsePostLogin.json();
    sessionStorage.setItem('currentUser', user.id)
    alert(JSON.stringify(user))

}
const put = async () => {   
    const postData =
    {
        Email: document.querySelector(".userName").value,
        password: document.querySelector(".password").value,
        firstName: document.querySelector(".firstName").value,
        lastName: document.querySelector(".lastName").value,
        id: sessionStorage.getItem('currentUser')
    };
   const userJson = sessionStorage.getItem('currentUser');
    
    const updateUser = await fetch('api/users', {
        method: 'PUT',
        headers: {
            'Content-Type': 'application / json'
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
            'Content-Type': 'application / json'
        },
        body: JSON.stringify(document.querySelector(".password").value)
    });
    let strength = document.getElementById("file")

    
    strength.value = await checking.json();
   
    if (strength.value < 2) {
        alert("enter a new stronger password");
        password.value = "";
    }
        
}
