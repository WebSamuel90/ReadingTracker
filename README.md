# \# Reading Tracker

# 

# En WPF-applikation för att hantera böcker, författare, genrer, språk och bokserier. Applikationen har stöd för CRUD, lässtatus, betyg, sökning och filtrering.

# 

# \## Tekniker

# 

# C#, .NET 10, WPF, MVVM, Entity Framework Core och SQL Server.

# 

# \## Kom igång

# 

# 1\. Klona repot och öppna lösningen i Visual Studio.

# 2\. Högerklicka på `ReadingTracker.Infrastructure` och välj \*\*Manage User Secrets\*\*.

# 3\. Lägg till följande konfiguration:

# 

# ```json

# {

# &#x20; "Server": "localhost",

# &#x20; "Database": "ReadingTracker"

# }

# ```

# 

# Ändra servernamnet vid behov. Anslutningen använder Windows Authentication.

# 

# 4\. Ange `ReadingTracker.Presentation` som Startup Project.

# 5\. Öppna Package Manager Console och välj `ReadingTracker.Infrastructure` som Default Project.

# 6\. Kör `Update-Database` för att skapa databasen och fylla den med demodata.

# 7\. Starta applikationen med F5.

# 

# \## Testning

# 

# CRUD, relationer, validering, sökning och filtrering har testats manuellt under utvecklingen.

# 

# \## AI-stöd

# 

# ChatGPT har använts som stöd för planering, felsökning, XAML och delar av implementationen.

