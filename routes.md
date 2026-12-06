| Adres | Kontroler.Akcja | Metoda HTTP |
| --- | --- | --- |
| `/` | `Home.Index` | GET |
| `/Home/Index` | `Home.Index` | GET |
| `/Home/Privacy` | `Home.Privacy` | GET |
| `/Home/Routes` | `Home.Routes` | GET |
| `/Home/Error` | `Home.Error` | GET |
| `/Home/HttpStatus` | `Home.HttpStatus` | GET |
| `/docs/{*path}` | `Home.Docs` | GET |
| `/Book` / `/Book/Index` | `Book.Index` | GET |
| `/Book/Details/{id:int}` | `Book.Details` | GET |
| `/Book/Create` | `Book.Create` | GET, POST |
| `/Book/Edit/{id}` | `Book.Edit` | GET, POST |
| `/Book/Delete/{id}` | `Book.Delete` | GET, POST |
| `/Book/Boom` | `Book.Boom` | GET |
| `/books/year/{year:int:min(1450)}` | `Book.ByYear` | GET |
| `/books/isbn/{isbn:regex(^\d{13}$)}` | `Book.ByIsbn` | GET |
| `/Book/Hello` | `Book.Hello` | GET |
| `/Book/Status` | `Book.Status` | GET |
| `/Book/Echo` | `Book.Echo` | GET |
| `/Book/Square/{id}` | `Book.Square` | GET |
| `/Book/Import` | `Book.Import` | POST |
| `/Book/Inspect` | `Book.Inspect` | GET |
| `/Admin` / `/Admin/Dashboard/Index` | `Dashboard.Index` | GET |
| `/Admin/Authors/Index` | `Authors.Index` | GET |
| `/Admin/Authors/Create` | `Authors.Create` | GET, POST |
| `/Gravity` / `/Gravity/Books/Index` | `Books.Index` | GET |
| `/Gravity/Books/Details/{id}` | `Books.Details` | GET |
| `/Gravity/Books/Create` | `Books.Create` | GET, POST |
| `/Gravity/Books/Edit/{id}` | `Books.Edit` | GET, POST |
| `/Gravity/Books/Delete/{id}` | `Books.Delete` | GET, POST |
| `/Gravity/Authors/{action}/{id?}` | `Authors.*` | GET, POST |
| `/Gravity/Publishers/{action}/{id?}` | `Publishers.*` | GET, POST |
| `/Gravity/BookLanguages/{action}/{id?}` | `BookLanguages.*` | GET, POST |
| `/Gravity/Reports` | `Reports.Index` | GET |
| `/Gravity/Reports/MergePublishers` | `Reports.MergePublishers` | POST |
