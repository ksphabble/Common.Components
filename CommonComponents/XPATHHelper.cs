using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace Common.Components
{
    /// <summary>
    /// 提供XPATH相关的静态方法
    /// </summary>
    public static class XPATHHelper
    {
        public const string XPATHValueTypes = ",InnerText,DirectInnter,InnerHtml,OuterHtml,JoinText,JoinURL,Attr,href,src,id,class,dir,value,alt";

        /// <summary>
        /// 从HtmlDocument对象中获取指定XPATH位置的值，该值为指定的类型，并可以应用一个客制化规则，如果XPATH值类型是JoinText或者JoinURL，则此XPATH对应多个子节点，需要把每个节点的文本拼接起来并且去重
        /// </summary>
        /// <param name="doc">HtmlDocument对象</param>
        /// <param name="strXPATH">XPATH位置</param>
        /// <param name="strXPATHValueType">XPATH位置的值类型</param>
        /// <param name="strXPATHCustRule">客制化规则（支持关键字"Substr-"为特定字符串之后的提取，"Remove-"为特定字符串删除）</param>
        /// <param name="strJoinChar">如果XPATH值类型是JoinText或者JoinURL的时候把每个节点的文本拼接起来的分隔符</param>
        /// <returns>返回一个结果的字符串</returns>
        public static string GetTextFromDocXAPTH(HtmlDocument doc, string strXPATH, string strXPATHValueType, string strXPATHCustRule, string strJoinChar = "")
        {
            string str_Output = string.Empty;
            if (!string.IsNullOrEmpty(strXPATH) && !string.IsNullOrEmpty(strXPATHValueType))
            {
                if (!(strXPATHValueType.Equals("JoinText") || strXPATHValueType.Equals("JoinURL")))
                {
                    HtmlNode _htmlNode = doc.DocumentNode.SelectSingleNode(strXPATH);
                    if (_htmlNode != null)
                    {
                        if (strXPATHValueType.Equals("Attr"))
                        {
                            const string str_Attrstr = "Attr-";
                            string[] arr_Rules = strXPATHCustRule.Split(';');
                            string arr_AttrKey = Array.Find(arr_Rules, s => s.StartsWith(str_Attrstr));
                            //从指定的Attr属性获取值
                            if (!string.IsNullOrEmpty(arr_AttrKey))
                            {
                                string str_SubStrKey = arr_AttrKey.Replace(str_Attrstr, "");
                                str_Output = _htmlNode.GetAttributeValue(str_SubStrKey, string.Empty).Trim();
                            }
                        }
                        else
                        {
                            //分别处理不同类型的XPATH值（InnerText,DirectInnterText,InnerHtml,OuterHtml有特别逻辑，其他的直接按照html attribute处理）
                            switch (strXPATHValueType)
                            {
                                case "InnerText": str_Output = _htmlNode.InnerText.Trim(); break;
                                case "DirectInnter": str_Output = _htmlNode.GetDirectInnerText().Trim(); break;
                                case "InnerHtml": str_Output = _htmlNode.InnerHtml.Trim(); break;
                                case "OuterHtml": str_Output = _htmlNode.OuterHtml.Trim(); break;
                                case "href": str_Output = NetHelper.RecombinateURL(_htmlNode.GetAttributeValue(strXPATHValueType, string.Empty).Trim()); break;
                                default: str_Output = _htmlNode.GetAttributeValue(strXPATHValueType, string.Empty).Trim(); break;
                            }
                        }
                    }
                    str_Output = RecombinateStringByCustRule(str_Output, strXPATHCustRule);
                }
                else
                {
                    //如果XPATH值类型是JoinText或者JoinURL，则此XPATH对应多个子节点，需要把每个节点的文本拼接起来并且去重
                    var html_subNodes = doc.DocumentNode.SelectNodes(strXPATH);
                    if (html_subNodes != null)
                    {
                        List<string> str_List = new List<string> { };
                        foreach (var _subNode in html_subNodes)
                        {
                            if (strXPATHValueType.Equals("JoinText"))
                            {
                                string str_Temp = RecombinateStringByCustRule(_subNode.InnerText.Trim(), strXPATHCustRule);
                                if (str_List.Contains(str_Temp)) continue;

                                str_List.Add(str_Temp);
                            }
                            if (strXPATHValueType.Equals("JoinURL"))
                            {
                                string str_InnerText = RecombinateStringByCustRule(_subNode.InnerText.Replace("\n", "").Trim(), strXPATHCustRule);
                                string str_URL = NetHelper.RecombinateURL(_subNode.GetAttributeValue("href", string.Empty)).Trim();
                                string str_Temp = str_URL + "|" + str_InnerText;
                                if (str_List.Contains(str_Temp)) continue;

                                str_List.Add(str_Temp);
                            }
                        }
                        str_Output = string.Join(strJoinChar, str_List);
                    }
                }
            }
            return str_Output;
        }

        private static string RecombinateStringByCustRule(string str_Input, string str_XPATH_CustRule = "")
        {
            const string str_Substr = "Substr-";
            const string str_Remove = "Remove-";
            const string str_Regex = "Regex-";
            const string str_Trim = "Trim";

            string str_Output = str_Input;

            if (!string.IsNullOrEmpty(str_XPATH_CustRule))
            {
                string[] arr_Rules = str_XPATH_CustRule.Split(';');
                string arr_SubstrKey = Array.Find(arr_Rules, s => s.StartsWith(str_Substr));
                string[] arr_RemoveKey = Array.FindAll(arr_Rules, s => s.StartsWith(str_Remove));
                string arr_RegexKey = Array.Find(arr_Rules, s => s.StartsWith(str_Regex));
                string arr_TrimKey = Array.Find(arr_Rules, s => s.StartsWith(str_Trim));

                //特殊提取字符串关键字
                if (!string.IsNullOrEmpty(arr_SubstrKey))
                {
                    string str_SubStrKey = arr_SubstrKey.Replace(str_Substr, "");
                    int i_StartIdx = -1;
                    int i_Length = -1;
                    if (str_SubStrKey.Contains(","))
                    {
                        string str_StartIdx = str_SubStrKey.Split(',')[0];
                        string str_Length = str_SubStrKey.Split(',')[1];
                        Int32.TryParse(str_StartIdx, out i_StartIdx);
                        Int32.TryParse(str_Length, out i_Length);

                        if (i_StartIdx >= 0 && i_Length > 0)
                        {
                            str_Output = str_Input.Substring(i_StartIdx, i_Length);
                        }
                    }
                    else
                    {
                        int int_TempidxInKey = -1;
                        if (Int32.TryParse(str_SubStrKey, out int_TempidxInKey) && int_TempidxInKey >= 0)
                        {
                            str_Output = str_Input.Substring(int_TempidxInKey);
                        }
                    }
                }
                //特殊删除关键字
                foreach (var item in arr_RemoveKey)
                {
                    string str_RemoveKey = item.Replace(str_Remove, "");
                    if (!string.IsNullOrEmpty(str_RemoveKey))
                    {
                        str_Output = str_Input.Replace(str_RemoveKey, "");
                    }
                }
                //正则表达式匹配
                if (!string.IsNullOrEmpty(arr_RegexKey))
                {
                    string str_RegexKey = arr_RegexKey.Replace(str_Regex, "");
                    MatchCollection match_RegRestuls = Regex.Matches(str_Input, str_RegexKey);
                    if (match_RegRestuls.Count > 0)
                    {
                        str_Output = match_RegRestuls[0].Value.ToString();
                    }
                }
                //移除所有空格
                if (!string.IsNullOrEmpty(arr_TrimKey))
                {
                    str_Output = str_Input.Trim().Replace(" ", string.Empty);
                }
            }

            return str_Output;
        }
    }
}
