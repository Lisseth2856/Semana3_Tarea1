function obtenerValores() {

    let num1 =
        parseFloat(document.getElementById("num1").value);

    let num2 =
        parseFloat(document.getElementById("num2").value);

    return [num1, num2];
}

// MOSTRAR RESULTADO
function mostrarResultado(resultado) {

    document.getElementById("resultado").innerHTML =
        "Resultado: " + resultado;
}

// SUMAR
function sumar() {

    let [num1, num2] = obtenerValores();

    mostrarResultado(num1 + num2);
}

// RESTAR
function restar() {

    let [num1, num2] = obtenerValores();

    mostrarResultado(num1 - num2);
}

// MULTIPLICAR
function multiplicar() {

    let [num1, num2] = obtenerValores();

    mostrarResultado(num1 * num2);
}

// DIVIDIR
function dividir() {

    let [num1, num2] = obtenerValores();

    if (num2 == 0) {

        mostrarResultado(
            "No se puede dividir para cero"
        );

    } else {

        mostrarResultado(num1 / num2);
    }
}