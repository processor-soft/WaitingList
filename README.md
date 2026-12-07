# Waiting List

A small Windows desktop app for keeping a restaurant waiting list: who's waiting, how many people are in their party, their phone number, and when they were seated.

## History

This app was written in December 2022 with C# and WinForms. It replaced an earlier waiting-list app written in [Lazarus](https://www.lazarus-ide.org/) (Free Pascal), which had in turn replaced an even older version made in Clickteam Fusion 2.5. All three versions did the same job. The source code for the Lazarus and Clickteam Fusion versions has since been lost.

## Features

- **Add a reservation:** enter a name, party size and phone number. The date and arrival time are filled in automatically.
- **Mark a reservation as arrived:** records the time the party was seated.
- **Delete a reservation**, or **clear the whole list** (with a confirmation).
- **Saves automatically:** every change is saved immediately, and the list is restored the next time the app starts.

Reservations are stored as GZip-compressed XML in the app's .NET user settings, so there is no database or data file to manage.

## Status

This project is no longer actively maintained. Later cleanups (what changed after commit c206e34e7888af6883c0d78f9282c5d5f2dd5cfd) have not been tested on Windows.

## License

[MIT](LICENSE)
