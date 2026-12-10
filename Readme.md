# Dalil-EduShop-Selenium-Testing

## Execution Summary

- **Total Tests Run:** 6 (SEL-01 to SEL-06)
- **Passed:** 6
- **Failed:** 0
- **Stability:** 100% (6/6 passed in 26.3s)
- **Bugs Found:** 0
- **Report:** `Dalil-EduShop-Selenium-Testing/Dalil-EduShop-Selenium-Testing/TestReport/index.html`

---

## How to Run (5 Steps)

1. **Start EduShop & PostgreSQL:** Make sure Docker is running with `edushop_frontend` (`http://localhost:4200`), `edushop_backend` (`http://localhost:5000`), and `edushop_postgres` (`localhost:5433`, database `ecommerce_db`).
2. **Open the Solution:** Open `Dalil-EduShop-Selenium-Testing/Dalil-EduShop-Selenium-Testing.slnx` in Visual Studio (or open a terminal in the repo root).
3. **Verify Configuration:** Check `Data/GlobalConstants.cs` for the base URL, Excel path (`TestData/EduShopTestData.xlsx`), PostgreSQL connection string, and report paths.
4. **Run the Tests:** In Visual Studio open **Test → Test Explorer → Run All Tests**, or run:
   ```powershell
   dotnet test Dalil-EduShop-Selenium-Testing\Dalil-EduShop-Selenium-Testing.slnx
   ```
5. **View the Report:** Open `Dalil-EduShop-Selenium-Testing/Dalil-EduShop-Selenium-Testing/TestReport/index.html` in any browser to view the dashboard, step logs, and screenshots.

---

## Automated Scenarios

| ID | Module | Scenario | Data Source / Verification |
| --- | --- | --- | --- |
| **SEL-01** | Account | Data-Driven Login | Reads `Login` sheet from Excel (`Valid`, `Error`, `Empty` cases) and verifies redirect or error alert |
| **SEL-02** | Account | Customer Registration and Login | Reads `Register` sheet, generates a unique email, registers, and logs in with the new credentials |
| **SEL-03** | Products | Data-Driven Product Search | Reads `Search` sheet (`Laptop`, `Headphones`, `Clean Code`, `missingitem2026`) and verifies matching products or `0 products found` |
| **SEL-04** | Products | Product Category Verification | Filters by `Books` category and compares UI products against PostgreSQL (`ecommerce_db`) |
| **SEL-05** | Cart | Add Product to Cart | Adds a product and verifies cart badge count, line price, and total price |
| **SEL-06** | Cart | Data-Driven Cart Quantity Validation | Reads `CartQuantity` sheet; verifies valid quantity (`2`) updates subtotal and invalid quantities (`0`, `-2`, `10`) are rejected |

---

## Project Structure

```text
Dalil-EduShop-Selenium-Testing/
├── AssistantMethods/
│   ├── Cart_AssistantMethods.cs
│   ├── Login_AssistantMethods.cs
│   ├── Register_AssistantMethods.cs
│   └── Search_AssistantMethods.cs
├── Data/
│   ├── CartQuantityData.cs
│   ├── GlobalConstants.cs
│   ├── RegisterUser.cs
│   ├── SearchData.cs
│   └── TestUser.cs
├── Helpers/
│   ├── CommonMethods.cs
│   ├── DbHelper.cs
│   ├── ManageDriver.cs
│   └── ReportManager.cs
├── POM/
│   ├── CartPage.cs
│   ├── HomePage.cs
│   ├── LoginPage.cs
│   ├── NavbarPage.cs
│   ├── ProductDetailPage.cs
│   └── RegisterPage.cs
├── TestData/
│   ├── EduShopTestData.xlsx
│   └── keywords.csv
├── TestMethods/
│   ├── Cart_TestMethods.cs
│   ├── Login_TestMethods.cs
│   ├── Products_TestMethods.cs
│   └── TestAssemblySetup.cs
└── TestReport/
    ├── index.html
    └── ScreenShots/
```

---

Developed as part of a course for [Dalil Information Technology](https://www.linkedin.com/company/dalil-information-technology-jo).

<img width="1128" height="191" alt="image" src="https://github.com/user-attachments/assets/0e1b05a0-3036-422a-9669-48575e4fb930" />
