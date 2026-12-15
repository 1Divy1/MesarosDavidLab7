namespace MesarosDavidLab7.Data;

// Sarcina 2: serviciul web a răspuns cu 409 Conflict,
// deoarece există deja o listă cu aceeași descriere.
public class DuplicateDescriptionException(string message) : Exception(message);
