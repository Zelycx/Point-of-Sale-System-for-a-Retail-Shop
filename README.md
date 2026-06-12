# POS System for a Retail Shop

A Windows Forms-based Point of Sale (POS) system for managing products, stocks, transactions, barcode generation, receipts, and sales records.  
Built with C#, MySQL, and PDF/barcode libraries.

## Features and Functionalities

## Features and Functionalities

### 1. User Authentication
- Secure login with username and password
- Role-based access control
- Role validation during login
- Show/hide password option
- Exit/quit confirmation before closing the program

### 2. Main POS Transaction System
- Display available products with stock greater than zero
- Search products by name or ID
- Filter products by category/class
- Add selected products to cart
- Set quantity using numeric input
- Prevent ordering more than available stock
- Automatically deduct stock after adding items to cart
- Remove selected item(s) from cart
- Cancel an entire transaction and return all items to stock
- Switch accounts while restoring stock properly
- Logout system with stock rollback
- Calculate total amount
- Calculate customer exchange/change
- Accept numeric keypad input for payment
- Clear payment input
- Generate receipt after checkout
- Save receipt as PDF
- Automatically update sales history after checkout

### 3. Product Management
- Add new products
- Choose between creating a new category or selecting an existing one
- Prevent duplicate product names
- Validate product price input
- Edit existing products
- Update product name, price, and category
- Prevent duplicate names during update
- Delete products with confirmation
- Search products in the edit/delete forms

### 4. Stock Management
- View all products with current stock levels
- Display stock status such as:
  - In Stocks
  - Low Stocks
  - Out of Stocks
- Search products by ID or name
- Add stock to selected products
- Remove stock from selected products
- Update stock quantity directly
- Refresh stock list after changes

### 5. Sales History and Reports
- Display stock condition report
- Show low-stock and out-of-stock counts
- Display sales history by selected date
- Show daily, weekly, monthly, and average sales summaries
- Mark sales records as refunded
- Generate PDF reports
- Switch between stock condition view and sales history view

## Additional Utility

### Barcode Generator
- Load products from the database
- Generate barcode based on product ID
- Display barcode preview on screen
- Export barcode to PDF
- Automatically open the generated barcode PDF

## Technologies Used
- C#
- Windows Forms
- MySQL
- iTextSharp / iText
- ZXing barcode library

## Database
The system uses a MySQL database named `retailshop`.

## Installation
1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore required NuGet packages.
4. Set up the MySQL database.
5. Update the connection string if needed.
6. Build and run the project.

## Notes
- The system uses product classes/categories.
- Inventory updates are reflected in the database.
- Receipts and barcode files are saved as PDF.
- The program is designed for retail shop operations.

## Screenshots

### Login Page
<img src="https://github.com/user-attachments/assets/6d4bb366-fcbe-4ee4-bb7b-a02906ac6e9f" width="350">

### Main POS Screen
<img src="https://github.com/user-attachments/assets/71d0187d-981b-44f2-b10a-a62f95e59a9f" width="900">

### Add Product
<img src="https://github.com/user-attachments/assets/c70df269-ad0c-470e-a090-bae51b4e9749" width="700">

### Edit Product
<img src="https://github.com/user-attachments/assets/fabd2f79-206f-4e96-aed3-7c5569c610c2" width="700">

### Delete Product
<img src="https://github.com/user-attachments/assets/fffe8082-e449-4e7a-97fe-9cc92476e907" width="500">

### Stock Management
<img src="https://github.com/user-attachments/assets/73a018da-e95b-4653-b394-aa49db4f5a04" width="750">

### Sales History
<img src="https://github.com/user-attachments/assets/8c829bf0-0cf2-4218-842c-b7a7eb12e5c9" width="900">

### Reports
<img src="https://github.com/user-attachments/assets/11288534-b3a4-42bb-8695-5723e7c18fca" width="900">

### Receipt Preview
<img src="https://github.com/user-attachments/assets/28cbebb1-501f-4b35-9565-551c73cd8155" width="600">

---

## Barcode Generator

### Barcode Generation Utility
<img src="https://github.com/user-attachments/assets/7b193071-efcd-47e4-80f6-d17051388905" width="700">

## Author
Yorong John Ezekiel Mores
