# 🏦 Bank Management System

A console-based banking application written in **C#** that demonstrates the core principles of **Object-Oriented Programming**: Encapsulation, Inheritance, Abstraction, Polymorphism, and Exception Handling.

> University project for the Object-Oriented Programming course.

---

## ✨ Features

- Create **Savings** and **Current** accounts
- **Deposit** money into any account
- **Withdraw** money with account-specific rules
- **Show balance** of any account by IBAN
- Friendly error messages instead of crashes (invalid input, insufficient funds, unknown IBAN)

---

## 🧱 Project Structure

| File | Role |
|------|------|
| `BankAccount.cs` | Abstract base class for all accounts |
| `SavingsAccount.cs` | Savings account (cannot go below zero) |
| `CurrentAccount.cs` | Current account (overdraft up to a limit) |
| `InsufficientFundsException.cs` | Custom exception for insufficient funds |
| `Program.cs` | Console menu and user interaction |

---

## 🎯 OOP Concepts in the Code

| Concept | Where it appears |
|---------|------------------|
| **Encapsulation** | `IBAN` is read-only; `Balance` has a `protected set`; `overdraftLimit` is `private`. The balance changes only through validated methods. |
| **Inheritance** | `SavingsAccount` and `CurrentAccount` inherit from `BankAccount`. |
| **Abstraction** | `BankAccount` is `abstract` and declares `Withdraw()` without a body. |
| **Polymorphism** | Calling `account.Withdraw(amount)` runs the version that belongs to the real account type. |
| **Exception Handling** | `InsufficientFundsException`, `ArgumentException` and `FormatException` are handled with `try/catch` in `Program`. |

---

## 💰 Account Rules

| | Savings Account | Current Account |
|---|---|---|
| Withdraw more than balance | ❌ Not allowed | ✅ Allowed up to the overdraft limit |
| Overdraft limit | — | 500 |
| Lowest possible balance | 0 | -500 |

**Example (Current account, balance 1000):**
- Withdraw `1400` → balance becomes `-400` ✅
- Then withdraw `200` → would reach `-600` ❌ rejected with `InsufficientFundsException`

---

## 🛡️ Validation & Error Handling

| Situation | Exception | Result |
|-----------|-----------|--------|
| Empty IBAN | `ArgumentException` | Error message shown |
| Negative starting balance | `ArgumentException` | Error message shown |
| Deposit of zero or negative amount | `ArgumentException` | Error message shown |
| Withdrawal beyond the allowed limit | `InsufficientFundsException` | Error message shown |
| Letters typed instead of a number | `FormatException` | "Please Enter a Valid Number" |
| IBAN not found | — | "Not Found" |

---

## 🚀 Getting Started

### Requirements
- [.NET SDK](https://dotnet.microsoft.com/download)
- Any editor (Visual Studio Code recommended)

### Run the project

```bash
git clone https://github.com/mohamedali206800-hub/BankSystem.git
cd BankSystem
dotnet run
```

---

## 🖥️ Usage

```
1- Create account:
2- Deposit
3- withdraw:
4- Show balance:
5- exit:
Choose:
```

**Sample session:**

```
Choose: 1
Enter IBAN: eg1
Enter Balance: 1000
Account Type: 1-savings 2-current
1
Account Created. Total Account 1

Choose: 3
Enter IBAN: eg1
Enter Withdraw value: 1500
Withdrawal amount exceeds available balance.

Choose: 3
Enter IBAN: eg1
Enter Withdraw value: 600
Withdrawed. New Balance: 400
```

---

## 🧰 Built With

- **C#**
- **.NET** console application
- **Visual Studio Code**

---

## 🔮 Future Improvements

- Add `Customer` and `Transaction` classes
- Transfers between accounts
- Interest calculation for savings accounts
- Save data to a file or database
- Unit tests

---

## 👤 Author

**Mohamed Ali**

- GitHub: [@mohamedali206800-hub](https://github.com/mohamedali206800-hub)
- LinkedIn: [Mohamed Ali](https://www.linkedin.com/in/mohamed-ali-a881aa339)
