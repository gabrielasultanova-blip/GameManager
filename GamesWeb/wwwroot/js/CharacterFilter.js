
async function loadCharacters() {
    // 1. Вземаме стойностите от полетата
    let search = document.getElementById("search").value;
    let role = document.getElementById("role").value;
    let sortOrder = document.getElementById("sortOrder").value;

    // 2. Подготвяме адреса на заявката
    let params = new URLSearchParams({
        search: search,
        role: role,
        sortOrder: sortOrder
    });

    // 3. Изпращаме заявката към контролера
    let response = await fetch(
        "/Character/GetFilteredCharacters?" + params
    );

    // 4. Преобразуваме JSON отговора в JavaScript обекти
    let characters = await response.json();

    // 5. Изчистваме старите редове от таблицата
    let tbody = document.getElementById("charactersTable");
    tbody.innerHTML = "";

    // 6. Добавяме ред за всеки намерен герой
    characters.forEach(function (character) {
        let row = document.createElement("tr");

        [
            character.firstName,
            character.lastName,
            character.role,
            character.age,
            character.gameTitle
        ].forEach(function (value) {
            let cell = document.createElement("td");
            cell.textContent = value ?? "";
            row.appendChild(cell);
        });

        // Колона с линкове за действия
        let actions = document.createElement("td");

        ["Edit", "Details", "Delete"].forEach(function (action, index) {
            if (index > 0) {
                actions.appendChild(document.createTextNode(" | "));
            }

            let link = document.createElement("a");
            link.href = "/Character/" + action + "/" + character.id;
            link.textContent = action;
            actions.appendChild(link);
        });

        row.appendChild(actions);
        tbody.appendChild(row);
    });
}

// Автоматично филтриране
document.getElementById("search")
    .addEventListener("input", loadCharacters);

document.getElementById("role")
    .addEventListener("input", loadCharacters);

document.getElementById("sortOrder")
    .addEventListener("change", loadCharacters);

// Изчистване на филтрите
document.getElementById("clearFilters")
    .addEventListener("click", function () {
        document.getElementById("search").value = "";
        document.getElementById("role").value = "";
        document.getElementById("sortOrder").value = "name_asc";

        loadCharacters();
    });
