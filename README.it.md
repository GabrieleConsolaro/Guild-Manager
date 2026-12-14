# GuildManager

[Read in English](README.md)

GuildManager è un gioco gestionale per terminale scritto in C#. Dirigi una gilda di avventurieri e decidi quanto oro spendere per reclutare, quali incarichi accettare e a quali eroi affidarli. Gli eroi restano impegnati fino alla fine della missione, e ogni incarico completato porta nuovo oro nel tesoro.

GuildManager è ancora in sviluppo. Nel [changelog](CHANGELOG.md#italiano) trovi le funzionalità incluse nella versione 1.0.0.

## Perché l'ho creato

Ho creato GuildManager per imparare a programmare e affinare le mie conoscenze di C#. Ho preso spunto dai software gestionali usati dalle aziende, come gli ERP, e ho unito quell'idea alla mia passione per i videogiochi. Ne è nato un piccolo gioco fantasy in cui gestisci il tesoro di una gilda, assegni gli eroi e segui le missioni.

## Avvio in locale

Installa l'SDK di .NET 10 ed esegui questo comando dalla cartella principale del repository in un terminale interattivo.

```sh
dotnet run --project GuildManager.csproj
```

Usa le frecce su e giù oppure **W** e **S** per muoverti nel menu. Premi **Invio** per selezionare un'opzione.

## Come si gioca

1. Recluta un eroe usando l'oro del tesoro della gilda.
2. Assegna una quest a un eroe libero. Ogni quest ha una durata e una ricompensa in oro.
3. Scegli **Close the guild for the day** per far avanzare di un giorno tutte le quest assegnate.
4. Quando una quest termina, la gilda riceve la ricompensa e l'eroe torna disponibile.

Usa **Check the treasury** per controllare quanto oro ha la gilda.

## Scelte di implementazione

- Il metodo generico `ScrollMenu<T>` gestisce la navigazione da tastiera per le voci del menu, gli eroi e le quest. Ogni chiamante passa una funzione che decide come mostrare le proprie voci.
- Quando passa un giorno, le quest pronte vengono raccolte in una lista separata. Dopo aver scorso la lista originale, la gilda accredita i premi e rimuove le quest concluse.
