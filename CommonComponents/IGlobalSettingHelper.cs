using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Components
{
    internal interface IGlobalSettingHelper
    {

        /// <summary>
        /// 初始化全局设置列表
        /// </summary>
        void InitDictionary();
        /// <summary>
        /// 导入全局设置列表至实例
        /// </summary>
        /// <param name="dicGlobalSettings"></param>
        void LoadGlobalSettingsList(Dictionary<string, string> dicGlobalSettings);
        /// <summary>
        /// 从输入字符串获取全局设置的值，并返回这个值是否来自默认值，输入的字符串必须为“全局设置名称|全局设置值类型|全局设置默认值”
        /// </summary>
        /// <param name="strInput">输入字符串</param>
        /// <param name="strValue">全局设置的值</param>
        /// <returns>所获取的值是否来自默认值</returns>
        bool GetGlobalSetting(string strInput, out object strValue);
        /// <summary>
        /// 从输入信息获取全局设置的值，并返回这个值是否来自默认值
        /// </summary>
        /// <param name="strSettingName">全局设置名称</param>
        /// <param name="strSettingType">全局设置值类型</param>
        /// <param name="strSettingDefaultValue">全局设置默认值</param>
        /// <param name="strValue">全局设置的值</param>
        /// <returns>所获取的值是否来自默认值</returns>
        bool GetGlobalSetting(string strSettingName, string strSettingType, string strSettingDefaultValue, out object strValue);
    }
}
