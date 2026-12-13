using System; 

 

namespace CateringOrderManager 

{ 

    class InvalidMenuSelectionException : Exception 

    { 

        public InvalidMenuSelectionException() 

            : base("Invalid item selection! Please choose a valid menu item number.") { } 

 

        public InvalidMenuSelectionException(string message) 

            : base(message) { } 

    } 

 

    class InvalidQuantityException : Exception 

    { 

        public InvalidQuantityException() 

            : base("Invalid quantity! Quantity must be a positive number.") { } 

 

        public InvalidQuantityException(string message) 

            : base(message) { } 

    } 

 

    class EmptyOrderException : Exception 

    { 

        public EmptyOrderException() 

            : base("No items were added to the order. Order cannot be processed.") { } 

 

        public EmptyOrderException(string message) 

            : base(message) { } 

    } 

 

    class InvalidPhoneNumberException : Exception 

    { 

        public InvalidPhoneNumberException() 

            : base("Invalid phone number! Phone number must be exactly 11 digits with no letters or symbols.") { } 

 

        public InvalidPhoneNumberException(string message) 

            : base(message) { } 

    } 

 

    class InvalidNameException : Exception 

    { 

        public InvalidNameException() 

            : base("Invalid name! Name must contain letters only. Numbers and symbols are not allowed.") { } 

 

        public InvalidNameException(string message) 

            : base(message) { } 

    } 

 

    class InvalidYesNoException : Exception 

    { 

        public InvalidYesNoException() 

            : base("Invalid input! Please type 'yes' or 'no' only.") { } 

 

        public InvalidYesNoException(string message) 

            : base(message) { } 

    } 

} 

 