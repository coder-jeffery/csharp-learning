namespace BookStore.entity;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName {
        get { return FirstName + " " + LastName; }
    }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string IsEmailConfirm { get; set; }


    public void ConfirmEmail(string token)
    {
        // if (isTokenValid)
        // {
        //     this.IsEmailConfirm = true;
        // }
    }
}