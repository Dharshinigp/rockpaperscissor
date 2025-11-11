function play(playerChoice) {
    fetch('/Game/Play', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'playerChoice=' + playerChoice
    })
        .then(response => response.json())
        .then(data => {
            document.getElementById('result').innerHTML =
                `You chose: ${data.playerChoice} <br>
             Computer chose: ${data.computerChoice} <br>
             Result: ${data.result}`;
        });
}
