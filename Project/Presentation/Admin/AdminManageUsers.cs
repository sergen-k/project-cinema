using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

public static class AdminManageUsers
{
  private static List<OptionBase> _options = new();
  private static UserLogic _userLogic = new();

  public static void Start()
  {
    while (true)
    {
      SearchableMenu menu = new();
      List<UserModel> allUsers = _userLogic.SelectAll();
      _options.Clear();
      foreach (var user in allUsers)
      {
        _options.Add(new ScrollOption($"{user.Id} - {user.Role} - {user.FirstName} {user.LastName} - {user.Email}"));
      }
      menu.SetOptions(_options);
      int option = menu.SelectOption();
      if (option == -1)
      {
        return;
      }
      else
      {
        AdminInspectUser.Start(allUsers[option]);
      }
    }
  }
}