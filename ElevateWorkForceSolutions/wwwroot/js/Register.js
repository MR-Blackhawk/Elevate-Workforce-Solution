function validatePassword() {
    // Get the values of the password and confirm password fields
    var password = document.getElementById("password").value;
    var confirmPassword = document.getElementById("confirmPassword").value;

    // Get the error message element
    var errorMessage = document.getElementById("errorMessage");

    // Check if the password and confirm password match
    if (password !== confirmPassword) {
        // Display the error message if passwords don't match
        errorMessage.textContent = "Passwords do not match!";
        return false;  // Prevent form submission
    } else {
        // Clear the error message if passwords match
        errorMessage.textContent = "";
        return true;  // Allow form submission
    }
}