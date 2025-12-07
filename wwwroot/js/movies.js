document.addEventListener("DOMContentLoaded", function () {
    const searchBox = document.getElementById("searchBox");
    const genreDropdown = document.getElementById("genreDropdown");
    const tableBody = document.getElementById("moviesTableBody");

    function updateMovies() {
        const search = searchBox.value.trim();
        const genre = genreDropdown.value;

        fetch(`/Movies/Filter?search=${search}&genreId=${genre}`)
            .then(response => response.json())
            .then(data => {
                tableBody.innerHTML = "";

                data.forEach(movie => {
                    const row = document.createElement("tr");

                    row.innerHTML = `
                        <td>${movie.title}</td>
                        <td>${movie.releaseYear}</td>
                        <td><img src="${movie.posterUrl}" style="height:90px;"></td>
                        <td>${movie.genres.join(", ")}</td>
                        <td>${movie.actors.join(", ")}</td>
                        <td>
                            <a class="btn btn-info btn-sm" href="/Movies/Details/${movie.id}">Details</a>
                            <a class="btn btn-warning btn-sm" href="/Movies/Edit/${movie.id}">Edit</a>
                            <a class="btn btn-danger btn-sm" href="/Movies/Delete/${movie.id}">Delete</a>
                        </td>
                    `;

                    tableBody.appendChild(row);
                });
            });
    }

    searchBox.addEventListener("input", updateMovies);
    genreDropdown.addEventListener("change", updateMovies);
});
