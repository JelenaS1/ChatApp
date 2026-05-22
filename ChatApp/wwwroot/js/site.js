(function () {

    var usersList = document.getElementById('usersList');
    var messagesList = document.getElementById('messagesList');
    var chatWithUserInfo = document.getElementById('chatWithUserInfo');
    var sendButton = document.getElementById('sendButton');
    var messageInput = document.getElementById('messageInput');

    if (!usersList || !messagesList) {
        return;
    }

    var connection = new signalR.HubConnectionBuilder()
        .withUrl('/chatHub')
        .build();

    connection.start()
        .catch(function (err) {
            console.error(err.toString());
        });

    var izabraniKorisnikId = null;

    function ucitajPoruke(korisnikId) {

        var ulogovaniKorisnikId = document.getElementById('ulogovaniKorisnikId').value;

        fetch('/Chat/DohvatiIstorijuPoruka?primalacId=' + korisnikId)
            .then(function (response) {
                if (!response.ok) {
                    throw new Error('Neuspesno ucitavanje poruka');
                }

                return response.json();
            })
            .then(function (poruke) {

                messagesList.innerHTML = '';

                if (poruke.length === 0) {
                    messagesList.innerHTML =
                        '<div class="text-muted">Nema poruka sa ovim korisnikom.</div>';
                    return;
                }

                poruke.forEach(function (poruka) {

                    var div = document.createElement('div');

                    var senderMessage = poruka.posiljalacId === ulogovaniKorisnikId;

                    div.classList.add('mb-2', 'd-flex');

                    if (senderMessage) {
                        div.classList.add('justify-content-end');
                    } else {
                        div.classList.add('justify-content-start');
                    }

                    div.innerHTML =
                        '<div class="border rounded p-2" style="max-width: 70%;">' +
                        '<div>' + poruka.sadrzaj + '</div>' +
                        '<small class="text-muted">' + poruka.datumSlanja + '</small>' +
                        '</div>';

                    messagesList.appendChild(div);
                });

                messagesList.scrollTop = messagesList.scrollHeight;
            })
            .catch(function () {
                alert('Ucitavanje poruka nije uspelo. Pokusajte ponovo.');
            });
    }

    // event delegation - slusa klik na korisnika
    document.addEventListener('click', function (e) {

        var card = e.target.closest('.user-card');

        if (!card) {
            return;
        }

        e.preventDefault();

        izabraniKorisnikId = card.getAttribute('data-user-id');

        var izabraniKorisnikIme = card.getAttribute('data-user-name');

        if (chatWithUserInfo) {
            chatWithUserInfo.textContent = 'Chat sa: ' + izabraniKorisnikIme;
        }

        document.querySelectorAll('.user-card').forEach(function (c) {
            c.classList.remove('border-primary');
        });

        card.classList.add('border-primary');

        var badge = card.querySelector('.new-message-badge');

        if (badge) {
            badge.classList.add('d-none');
        }

        ucitajPoruke(izabraniKorisnikId);
    });

    sendButton.addEventListener('click', function () {
        var tekst = messageInput.value;

        if (!izabraniKorisnikId) {
            alert('Prvo izaberite korisnika.');
            return;
        }

        if (!tekst.trim()) {
            return;
        }

        connection.invoke('PosaljiPoruku', izabraniKorisnikId, tekst)
            .catch(function (err) {
                console.error(err.toString());
            });

        messageInput.value = '';
    });

    connection.on('PrimiPoruku', function (posiljalacId, primalacId, sadrzaj, datumSlanja) {

        if (primalacId === izabraniKorisnikId || posiljalacId === izabraniKorisnikId) {
            ucitajPoruke(izabraniKorisnikId);
            return;
        }

        var userCard = document.querySelector('.user-card[data-user-id="' + posiljalacId + '"]');

        if (userCard) {
            var badge = userCard.querySelector('.new-message-badge');

            if (badge) {
                badge.classList.remove('d-none');
            }
        }

    });

    messageInput.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            sendButton.click();
        }
    });

})();
