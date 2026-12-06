# Assignment — Tour Management

A C# application built with SQL Server featuring authentication and CRUD operations.

## Features

* **Authentication (`Form1` & `Form2`):** User login and registration flow with password masking.
* **HomePage CRUD (`Form4`):**
  * **Create:** Add new records (`Id`, `Name`, `Phone Number`, `Destination`) to SQL Server.
  * **Search:** Search records by numeric `Id` and load matching details into the form and `DataGridView`.
  * **Update & Delete:** Search by `Id` first, then update or delete the selected record.
  * **Clear:** Reset input fields and reload records into the `DataGridView`.

## Tech Stack

* **Language:** C#
* **Database:** Microsoft SQL Server

## Database Setup

Run the following SQL script in SQL Server Management Studio (SSMS) to create the database and `Users` table:
