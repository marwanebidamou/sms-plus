# SMS+

A Windows desktop app for managing contacts and sending bulk messages. I built it as a student in February 2017. It is a larger, English-language version of my [SMS Campaign Manager](https://github.com/marwanebidamou/sms-campaign-manager).

## Features

- Sign up, login and user management
- Contacts, companies and segments: add, edit, delete and search
- Bulk SMS through a GSM modem, using AT commands over a serial port

Email and WhatsApp are only partly built. The email button sends a fixed test message, and the WhatsApp screen uses placeholder login details.

## Built with

- C# and Windows Forms, .NET Framework 4.5.2
- SQL Server, accessed with ADO.NET and stored procedures
- Gmail API, AE.Net.Mail and Whatsapp.NET
- Bunifu UI 1.52

## Running it

You need Windows, Visual Studio, SQL Server and the Bunifu UI library. Bunifu is a commercial library, so it is not included. The other packages are restored with NuGet.

The database script is not included, so the app does not run as it is. The connection string is in `SMS+/Class/DAL/DataAccessLayer.cs`.

The project also expects a Google OAuth client file at `SMS+/client_secret.json.json`. Create your own in the Google Cloud console, and do not commit it.

## Credits

Parts of the Gmail code are based on online samples, including Google's Gmail API .NET quickstart.
