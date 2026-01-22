 E-Commerce Payment System (C#)

📌 Overview
This project demonstrates the use of **abstract classes** in C# to model different payment methods in an e-commerce system.  
The abstract class `Payment` defines the common structure and behavior for all payment types, while derived classes implement specific payment logic.

---

🏗️ Abstract Class: `Payment`
The `Payment` class serves as the foundation for all payment methods.

 Properties
- **Amount**: The payment amount (decimal).
- **TransactionId**: Unique identifier for the transaction (string).
- **PaymentDate**: Date and time of the transaction (DateTime).

Methods
- **ProcessPayment()** *(abstract)* → Validates and processes the payment, returns a boolean.
- **GetTransactionDetails()** *(abstract)* → Returns transaction details as a string.
- **GenerateReceipt()** *(concrete)* → Prints a payment receipt with transaction information.

---

🔑 Derived Classes

 1. CreditCardPayment
- **Additional Properties**: CardNumber, CVV, ExpiryDate  
- **ProcessPayment()**: Validates card number length, CVV format, and expiry date.  
- **GetTransactionDetails()**: Returns masked card details and transaction info.

---

 2. PayPalPayment
- **Additional Properties**: Email, PayPalTransactionId  
- **ProcessPayment()**: Validates email format and PayPal transaction ID.  
- **GetTransactionDetails()**: Returns PayPal transaction details.

---

 3. CashOnDelivery
- **Additional Properties**: DeliveryAddress, ContactNumber  
- **ProcessPayment()**: Validates delivery address and contact number.  
- **GetTransactionDetails()**: Returns delivery details.
- 
---

🛠️ Tech Stack
- Language: **C#**
- Paradigm: **Object-Oriented Programming (OOP)**
- Concepts: **Abstraction, Inheritance, Polymorphism**
