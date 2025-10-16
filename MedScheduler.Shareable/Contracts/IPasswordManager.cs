namespace MedScheduler.Shareable.Contracts;

public interface IPasswordManager
{
    string EncryptPassword(string password);
    bool DecryptPassword(string hashedPassword, string enteredPassword);
}