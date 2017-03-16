# SMS+

A Windows desktop app for managing contacts and sending bulk SMS and email. I built it as a student in February and March 2017. It is a larger, English-language version of my [SMS Campaign Manager](https://github.com/marwanebidamou/sms-campaign-manager).

## Features

- Sign up, login and user management
- Contacts, companies and segments: add, edit, delete and search
- Bulk SMS through a GSM modem, using AT commands over a serial port
- Bulk email through Gmail SMTP
- Searchable history of sent SMS and emails

The WhatsApp button does nothing. An early WhatsApp screen was removed.

## Built with

- C# and Windows Forms, .NET Framework 4.5.2
- SQL Server, accessed with ADO.NET and stored procedures
- Bunifu UI 1.52

## Running it

You need Windows, Visual Studio, SQL Server and the Bunifu UI library. Bunifu is a commercial library, so it is not included. The other packages are restored with NuGet.

1. Run `Database/SMS+.sql` to create the database. It contains the tables, views and stored procedures, but no data.
2. Check the connection string in `SMS+/Class/DAL/DataAccessLayer.cs`.
3. Add a first administrator:

   ```sql
   USE [SMS+];
   EXEC AddUser @UserFName = N'Admin', @UserLName = N'Admin', @UserLogin = N'admin',
                @UserPassword = N'<your password>', @Admin = 1, @Active = 1;
   ```

The email address and password used for sending are typed in the Settings screen and are not saved.
