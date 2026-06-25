using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberSystemsTrainer
{
    /// <summary>
    /// Хранит информацию о текущем авторизованном пользователе.
    /// Используется для доступа к данным пользователя из любой точки приложения.
    /// </summary>
    public static class UserSession
    {
        /// <summary>
        /// Идентификатор текущего авторизованного пользователя.
        /// Значение -1 означает, что пользователь не авторизован (гость).
        /// </summary>
        public static int CurrentUserId { get; set; } = -1;
    }
}