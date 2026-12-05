const campoValor = document.getElementById("Valor");
campoValor.addEventListener("input", function () {
    let valor = this.value;
    valor = valor.replace(/[^\d,]/g, "");
    const primeiraVirgula = valor.indexOf(",");
    if (primeiraVirgula !== -1) {
        valor = valor.slice(0, primeiraVirgula + 1) +
        valor.slice(primeiraVirgula + 1).replace(/,/g, "").slice(0, 2);
    }
    this.value = valor;
});