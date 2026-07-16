using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Services;
using Newtonsoft.Json;
using System;

namespace GeneralUI.Service
{
    public class AuthnAndAuthzService : IAuthnAndAuthzService
    {
        public LoginState GetLoginState()
        {
            try
            {
                LoginState loginState = JsonConvert.DeserializeObject<LoginState>(Settings.Default.LoginState);
                if (loginState != null)
                {
                    return loginState;
                }
                else
                {
                    return new LoginState();
                }
            }
            catch (Exception ex)
            {
                return new LoginState();
            }
        }

        public string GetPassword(Role role)
        {
            string str = string.Empty;
            switch (role)
            {
                case Role.Operator:

                    break;
                case Role.Engineer:
                    
                    break;
                case Role.Admin:
                  
                    break;
                default:
                    break;
            }
            return str;
        }

        public void SetLoginState(LoginState state)
        {
            try
            {
                Settings.Default.LoginState = JsonConvert.SerializeObject(state);
                Settings.Default.Save();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
