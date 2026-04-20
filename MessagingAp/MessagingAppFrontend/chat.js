let selectedUser = null;

window.onload = function () {
    const username = localStorage.getItem("username");
    const myUsernameSpan = document.getElementById("myUsername");

    if (myUsernameSpan) {
        myUsernameSpan.innerText = username;
    }

    if (!username) {
        alert("Lütfen önce giriş yapın!");
        window.location.href = "index.html";
    }

    loadUsers();
    setInterval(loadMessages, 3000);
};

function loadUsers() {
    fetch("https://localhost:7192/User/GetAllUsers")
        .then(res => res.json())
        .then(users => {
            const userListDiv = document.getElementById("userList");
            userListDiv.innerHTML = "<h3>Kullanıcılar</h3>";

            const myUsername = localStorage.getItem("username");
            let hasUsers = false;

            users.forEach(user => {
                if (user.username !== myUsername) {
                    hasUsers = true;
                    const userDiv = document.createElement("div");
                    userDiv.classList.add("user");
                    userDiv.innerText = user.username;
                    userDiv.onclick = () => selectUser(user.username);
                    userListDiv.appendChild(userDiv);
                }
            });

            if (!hasUsers) {
                userListDiv.innerHTML += "<div class='info'>Başka kullanıcı yok</div>";
            }
        })
        .catch(err => {
            console.error("Kullanıcılar yüklenemedi:", err);
            document.getElementById("userList").innerHTML = "<div class='info'>Kullanıcı listesi alınamadı</div>";
        });
}

function selectUser(username) {
    selectedUser = username;
    document.getElementById("receiverUsername").value = username;
    document.getElementById("chatWithUser").innerText = username + " ile sohbet ediyorsunuz";
    loadMessages();
}

function selectManualUser() {
    const username = document.getElementById("receiverUsername").value;
    if (!username) {
        alert("Lütfen bir kullanıcı adı girin!");
        return;
    }
    selectUser(username);
}

function sendMessage() {
    if (!selectedUser) {
        alert("Lütfen önce bir kullanıcı seçin veya kullanıcı adı girin!");
        return;
    }

    const message = document.getElementById("messageInput").value;
    const accessCode = localStorage.getItem("accessCode");

    if (!message) return;

    fetch("https://localhost:7192/Message/SendMessage", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            targetUsername: selectedUser,
            messageContent: message,
            code: accessCode
        })
    })
        .then(res => res.json())
        .then(data => {
            console.log("Cevap:", data);
            document.getElementById("messageInput").value = "";
            loadMessages();
        })
        .catch(err => console.error("Hata:", err));
}

function loadMessages() {
    if (!selectedUser) return;

    const username = localStorage.getItem("username");

    fetch(`https://localhost:7192/Message/GetMessages?username=${username}`)
        .then(res => res.json())
        .then(messages => {
            const container = document.getElementById("messages");
            if (!container) return;

            const filteredMessages = messages.filter(msg =>
                (msg.senderUsername === selectedUser && msg.targetUsername === username) ||
                (msg.senderUsername === username && msg.targetUsername === selectedUser)
            );

            container.innerHTML = "";

            if (filteredMessages.length > 0) {
                filteredMessages.forEach(msg => {
                    const div = document.createElement("div");
                    if (msg.senderUsername === username) {
                        div.classList.add("message", "my-message");
                        div.innerText = `Ben: ${msg.messageContent}`;
                    } else {
                        div.classList.add("message", "other-message");
                        div.innerText = `${msg.senderUsername}: ${msg.messageContent}`;
                    }
                    container.appendChild(div);
                });
            } else {
                container.innerHTML = "<div>Henüz mesaj yok</div>";
            }

            container.scrollTop = container.scrollHeight;
        })
        .catch(err => console.error("Mesajlar alınamadı:", err));
}