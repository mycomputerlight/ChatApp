let isLogin = true;

// Sayfa açıldığında register alanlarını gizle
window.onload = function () {
    document.getElementById("name").style.display = "none";
    document.getElementById("surname").style.display = "none";
    document.getElementById("mail").style.display = "none";
};

function toggleForm() {
    isLogin = !isLogin;

    document.getElementById("form-title").innerText =
        isLogin ? "Giriş Yap" : "Kayıt Ol";

    document.getElementById("toggle-text").innerHTML =
        isLogin
            ? 'Hesabın yok mu? <span onclick="toggleForm()">Kayıt ol</span>'
            : 'Zaten hesabın var mı? <span onclick="toggleForm()">Giriş yap</span>';

    const name = document.getElementById("name");
    const surname = document.getElementById("surname");
    const mail = document.getElementById("mail");

    if (isLogin) {
        name.style.display = "none";
        surname.style.display = "none";
        mail.style.display = "none";
    } else {
        name.style.display = "block";
        surname.style.display = "block";
        mail.style.display = "block";
    }
}


function submitForm() {
    const name = document.getElementById("name").value;
    const surname = document.getElementById("surname").value;
    const mail = document.getElementById("mail").value;
    const username = document.getElementById("username").value;
    const password = document.getElementById("password").value;

    const url = isLogin
        ? "https://localhost:7192/User/Login"
        : "https://localhost:7192/User/Register";

    const body = isLogin
        ? {
            username: username,
            password: password
        }
        : {
            name: name,
            surname: surname,
            mail: mail,
            username: username,
            password: password
        };

    fetch(url, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    })
        .then(res => res.json())  // Direkt JSON'a çevir
        .then(data => {
            alert(data.message);

            if (isLogin) {
                if (data.code && data.username && data.username !== "undefined") {
                    localStorage.setItem("accessCode", data.code);
                    localStorage.setItem("username", data.username);
                    alert("Giriş başarılı.");
                    window.location.href = "chat.html";
                } else {
                    alert("Kullanıcı bilgileri geçersiz.")
                    localStorage.clear(); //localstroge temzile
                }


            }
        })
        .catch(err => {
            alert("Hata: " + err.message);
            console.error(err);
        });
}