using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Common.Components
{
    /// <summary>
    /// 提供全局设置相关的帮助类实例
    /// </summary>
    public class GlobalSettingHelper : IGlobalSettingHelper
    {
        Dictionary<string, string> dic_Settings;
        public GlobalSettingHelper() { }
        public GlobalSettingHelper(Dictionary<string, string> dicGlobalSettings)
        {
            InitDictionary();
            dic_Settings = dicGlobalSettings;
        }

        public void InitDictionary()
        {
            if (dic_Settings == null)
            {
                dic_Settings = new Dictionary<string, string>();
            }
        }

        public void LoadGlobalSettingsList(Dictionary<string, string> dicGlobalSettings)
        {
            InitDictionary();
            dic_Settings = dicGlobalSettings;
        }

        public bool GetGlobalSetting(string strInput, out object strValue)
        {
            string strSettingName = strInput.Split('|')[0];
            string strSettingType = strInput.Split('|')[1];
            string strSettingDefaultValue = strInput.Split('|')[2];
            return GetGlobalSetting(strSettingName, strSettingType, strSettingDefaultValue, out strValue);
        }

        public bool GetGlobalSetting(string strSettingName, string strSettingType, string strSettingDefaultValue, out object strValue)
        {
            InitDictionary();
            bool IsDefaultValue = false;
            string str_TempOut = string.Empty;

            if (dic_Settings.ContainsKey(strSettingName))
            {
                str_TempOut = dic_Settings[strSettingName].ToString();
                IsDefaultValue = false;
            }
            else
            {
                str_TempOut = strSettingDefaultValue;
                IsDefaultValue = true;
            }

            if (strSettingType.Equals("int") || strSettingType.Equals("Int32"))
            {
                int int_Out = -1;
                int.TryParse(str_TempOut, out int_Out);
                strValue = int_Out;
            }
            else if (strSettingType.Equals("bool") || strSettingType.Equals("Boolean"))
            {
                bool bl_out = false;
                bool.TryParse(str_TempOut, out bl_out);
                strValue = bl_out;
            }
            else
            {
                strValue = str_TempOut;
            }

            return IsDefaultValue;
        }
    }
}
