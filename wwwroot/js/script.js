console.log("Espresso Basics loaded");
const menuButton = document.querySelector(".menu-button");
const nav = document.querySelector("nav");

menuButton.addEventListener("click", () => {
nav.classList.toggle("open");
});