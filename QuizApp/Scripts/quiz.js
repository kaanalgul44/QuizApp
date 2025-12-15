
setInterval(bak, 1000);

var sayac_ = $("#sure").text();
var sayac = parseInt(sayac_);

//alert(sayac);
//function bak() {
//    if (sayac > 0) {
//        sayac = sayac - 1;
//        $("#sure").text(sayac);
//    }
//    else {
//        $("#sure").text("süre bitti");
//    }
//}
var elem = document.getElementById("myBar");
function bak() {

    if (sayac > 0) {
        sayac = sayac - 1;
        $("#sure").text(sayac);
        elem.style.width = sayac + "%";
    }
    else {
        $(location).attr('href', 'Route');

    }
}
// Contact form submission handling
document.getElementById("contactForm")?.addEventListener("submit", function (event) {
    event.preventDefault(); // Formun sayfayı yenilemesini engeller
    document.getElementById("formResponse").textContent = "Your message has been successfully sent. Thank you!";
    document.getElementById("formResponse").style.color = "#4CAF50"; // Başarılı mesajı yeşil renkte gösterir
});

// Registration form submission handling (for demonstration only)
document.getElementById("registerForm")?.addEventListener("submit", function (event) {
    event.preventDefault(); // Formun sayfayı yenilemesini engeller
    alert("Registration successful!");
});
