const baseUrl = "http://localhost:5123/api/Logs";

function jwtLogout() {
    localStorage.removeItem("JWT");
    window.location.href = "login.html";
}

function fillLogsData(number) {
    const jwt = localStorage.getItem("JWT");
    if (!jwt) {
        window.location.href = "login.html";
        return;
    }

    $.ajax({
        url: `${baseUrl}/Get/${number}?orderBy=0`,
        headers: { "Authorization": `Bearer ${jwt}` }
    }).done(function (logs) {
        renderLogCards(logs);
    }).fail(function () {
        alert("Error loading logs or unauthorized.");
        jwtLogout();
    });
}

function renderLogCards(logs) {
    const $ph = $("#placeholder");
    $ph.empty();

    if (!logs || logs.length === 0) {
        $ph.html("<p>No logs found.</p>");
        return;
    }

    for (let log of logs) {
        const html = `
        <div class="col-sm-6 mb-3">
            <div class="card">
                <div class="card-header">[Level ${log.level}] ${new Date(log.timestamp).toLocaleString()}</div>
                <div class="card-body">
                    <p>${log.message}</p>
                    ${log.error ? `<pre class="text-danger">${log.error}</pre>` : ""}
                </div>
            </div>
        </div>`;
        $ph.append(html);
    }
}

$(function () {
    // Comprobar JWT
    if (!localStorage.getItem("JWT")) {
        window.location.href = "login.html";
        return;
    }

    // Cargar logs inicial
    fillLogsData($("#logCount").val());

    // Actualizar logs cuando cambia la selección
    $("#refreshButton").click(() => {
        fillLogsData($("#logCount").val());
    });

    // Logout
    $("#logoutBtn").click(() => {
        jwtLogout();
    });
});
