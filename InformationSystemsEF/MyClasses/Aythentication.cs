using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;
using Microsoft.EntityFrameworkCore;

namespace InformationSystemsEF.MyClasses
{
    public class Aythentication
    {
        private static int _userId = -1;
        private static string _userName = "";
        private static int _roleId = -1;
        private static string _roleName = "";
        public static bool AuthUser(string login, string password)
        {
            try
            {
                using (var context = new InformationSystemsEF.MyEF.ApplicationContext())
                {
                    // Ищем пользователя с указанным логином и паролем
                    var user = context.Users
                        .Include(u => u.Role)  // Загружаем роль пользователя
                        .FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user != null)
                    {
                        // Сохраняем данные авторизованного пользователя
                        _userId = user.Id;
                        _userName = user.Name;
                        _roleId = user.RoleId;
                        _roleName = user.Role?.Title ?? "Неизвестно";

                        return true;
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ошибка авторизации: {ex.Message}",
                    "Ошибка", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }


        public static bool UserIsAuthorized()
        {
            return _userId != -1;
        }

        public static int GetCurrentUserId()
        {
            return _userId;
        }

        public static string GetCurrentUserName()
        {
            return _userName;
        }

        public static bool UserIsReader()
        {
            return _roleId == 1;
        }

        public static bool UserIsWorker()
        {
            return _roleId == 2;
        }

        public static bool UserIsAdmin()
        {
            return _roleId == 3;
        }

        public static int GetUserRoleId()
        {
            return _roleId;
        }

        public static string GetUserRoleName()
        {
            return _roleName;
        }

        public static void Logout()
        {
            _userId = -1;
            _userName = "";
            _roleId = -1;
            _roleName = "";
        }
    }
}
