using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Common.Components
{
    /// <summary>
    /// 提供一些通用的的静态方法
    /// </summary>
    public static class CommonFunctions
    {
        #region Dates
        /// <summary>
        /// 把一个字符串转换成日期格式
        /// </summary>
        /// <param name="strInputDate">需要转换的字符串</param>
        /// <param name="dateFormat">指定的日期格式</param>
        /// <returns>日期字符串</returns>
        public static string DateFormat(string strInputDate, string dateFormat = "yyyy/MM/dd")
        {
            if (string.IsNullOrEmpty(strInputDate)) return string.Empty;

            string str_InputDate_Temp = strInputDate.Replace("-", "/");
            if (str_InputDate_Temp.Contains(" "))
            {
                str_InputDate_Temp = str_InputDate_Temp.Substring(0, str_InputDate_Temp.IndexOf(" "));
            }
            if (str_InputDate_Temp.Contains(":"))
            {
                str_InputDate_Temp = str_InputDate_Temp.Substring(str_InputDate_Temp.IndexOf(":") + 1);
            }
            if (str_InputDate_Temp.Contains("："))
            {
                str_InputDate_Temp = str_InputDate_Temp.Substring(str_InputDate_Temp.IndexOf("：") + 1);
            }

            IFormatProvider ifp = new CultureInfo("zh-CN", true);
            //DateTime dt_temp = DateTime.ParseExact(str_InputDate_Temp, "yyyyMMdd", ifp);
            DateTime dt_temp;
            if (!DateTime.TryParse(str_InputDate_Temp, ifp, DateTimeStyles.None, out dt_temp))
            {
                if (!DateTime.TryParseExact(str_InputDate_Temp, "yyyyMMdd", ifp, DateTimeStyles.None, out dt_temp))
                {
                    return string.Empty;
                }
            }
            return DateFormat(dt_temp);
        }

        /// <summary>
        /// 把一个日期对象转换成日期并以指定的格式输出
        /// </summary>
        /// <param name="dtInputDate">日期对象</param>
        /// <param name="dateFormat">指定的日期格式</param>
        /// <returns>日期字符串</returns>
        public static string DateFormat(DateTime dtInputDate, string dateFormat = "yyyy/MM/dd")
        {
            if (dtInputDate == null) return string.Empty;

            return dtInputDate.ToString(dateFormat);
        }

        public static bool IsStringDateFormat(string strInput)
        {
            return !string.IsNullOrEmpty(DateFormat(strInput));
        }
        #endregion

        #region MD5 calculator
        /// <summary>
        /// 计算对象MD5值，若传入字符串是文件路径则计算文件MD5，否则计算字符串的MD5
        /// </summary>
        /// <param name="varString">传入字符串</param>
        /// <returns></returns>
        public static string MD5Encrypt(String varString, out string str_OutMsg)
        {
            str_OutMsg = String.Empty;
            try
            {
                MD5 _md5 = new MD5CryptoServiceProvider();
                StringBuilder _sb = new StringBuilder();
                byte[] retVal;
                if (File.Exists(varString))
                {
                    FileStream _file = new FileStream(varString, FileMode.Open, FileAccess.Read);
                    retVal = _md5.ComputeHash(_file);
                    for (int i = 0; i < retVal.Length; i++)
                    {
                        _sb.Append(retVal[i].ToString("x2"));
                    }
                    _file.Dispose();
                }
                else
                {
                    byte[] bytHash = Encoding.UTF8.GetBytes(varString);
                    retVal = _md5.ComputeHash(bytHash);
                    for (int i = 0; i < retVal.Length; i++)
                    {
                        _sb.Append(retVal[i].ToString("X").PadLeft(2, '0'));
                    }
                }
                _md5.Dispose();
                return _sb.ToString().ToUpper();
            }
            catch (Exception ex)
            {
                str_OutMsg = ex.Message;
                return String.Empty;
            }

        }

        /// <summary>
        /// 计算传入字符串的MD5
        /// </summary>
        /// <param name="varString">传入字符串</param>
        /// <returns></returns>
        public static string MD5EncryptString(String varString, out string str_OutMsg)
        {
            str_OutMsg = String.Empty;
            try
            {
                MD5 _md5 = new MD5CryptoServiceProvider();
                StringBuilder _sb = new StringBuilder();
                byte[] retVal;

                byte[] bytHash = Encoding.UTF8.GetBytes(varString);
                retVal = _md5.ComputeHash(bytHash);
                for (int i = 0; i < retVal.Length; i++)
                {
                    _sb.Append(retVal[i].ToString("X").PadLeft(2, '0'));
                }

                _md5.Dispose();
                return _sb.ToString().ToUpper();
            }
            catch (Exception ex)
            {
                str_OutMsg = ex.Message;
                return String.Empty;
            }

        }
        #endregion

        #region Common Functions
        /// <summary>
        /// 为两个对象赋值，当方向为0时把对象1的值赋给对象2，当方向为1时把对象2的值赋给对象1，可以指定当两个对象类型不同时强制转换类型，当系统尝试强制转换类型出错时返回一个错误信息
        /// </summary>
        /// <param name="obj1">对象1</param>
        /// <param name="obj2">对象2</param>
        /// <param name="Direction">赋值方向</param>
        /// <param name="ForceTypeChange">是否尝试强制转换类型</param>
        /// <param name="Exception">当系统尝试强制转换类型出错时返回一个错误信息</param>
        /// <returns>赋值动作是否成功</returns>
        public static bool SetObject(ref object obj1, ref object obj2, int Direction, bool ForceTypeChange, out string Exception)
        {
            Exception = string.Empty;
            try
            {
                if (obj1.GetType().Equals(obj2.GetType()))
                {
                    if (Direction.Equals(0))
                    {
                        obj2 = obj1;
                        return true;
                    }
                    else if (Direction.Equals(1))
                    {
                        obj1 = obj2;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (ForceTypeChange)
                    {
                        if (Direction.Equals(0))
                        {
                            obj2 = Convert.ChangeType(obj1, obj2.GetType());
                            return true;
                        }
                        else if (Direction.Equals(1))
                        {
                            obj1 = Convert.ChangeType(obj2, obj1.GetType());
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Exception = ex.Message;
                return false;
            }
        }
        #endregion
    }
}
