Package Manager Console From the Database folder.  Verified.  If it doesn't work, close Visual Studio and reopen.
Scaffold-DbContext "Server=192.168.1.3;Database=TradingCardsWikiQA;Trusted_Connection=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Entities -Project Database -force -StartupProject Database -Context TradingCardsWikiContext
