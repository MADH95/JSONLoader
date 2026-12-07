using DiskCardGame;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;
using JSONLoader3.Subperipheral.PostLoadUtils;
using Card = JSONLoader3.Cores.JSONLoaderV2Support.Schemas.Card;
using Nightly = JSONLoader3.JSONLoader3;

namespace JSONLoader.API
{
    public static class JSONLoaderAPI
    {
        // public static List<string> customFileExtensionExceptions = new List<string>();
        //
        // public class ConfigilAction
        // {
        //     public string actionName { get; set; }
        //     public List<string> fields { get; set; }
        //     public Action<Dictionary<string, string>> functionToCall { get; set; }
        // }
        //
        // public static List<ConfigilAction> customActionList = new List<ConfigilAction>();
        // public static void AddAction(ConfigilAction action)
        // {
        //     customActionList.Add(action);
        // }
        //
        // public static void AddActions(List<ConfigilAction> actions)
        // {
        //     customActionList.AddRange(actions);
        // }
        //
        // public static event Func<Dictionary<string, string>, Dictionary<string, string>> ModifyVariableList;
        //
        // public static Dictionary<string, string> GetModifiedVariableList(Dictionary<string, string> variables)
        // {
        //     if (ModifyVariableList == null) return variables;
        //     return ModifyVariableList(variables);
        // }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddCard(string json)
        {
            AddCards(Assembly.GetCallingAssembly(), json);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddCards(params string[] json)
        {
            AddCards(Assembly.GetCallingAssembly(), json);
        }

        private static void AddCards(Assembly caller, params string[] json)
        {
            foreach (string card in json)
            {
                try
                {
                    CallOperation operation = CallOperationMaker.CreateOperation<Card>(Operator.ADD, caller, card, true);
                    OperationManager.ExecuteOperation(operation);
                }
                catch (Exception ex)
                {
                    Nightly.FormatLogger("ERROR", "JSONLoaderShell", $"Failed to add card using JSONLoader API: {ex}");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void RemoveCard(string json)
        {
            RemoveCards(Assembly.GetCallingAssembly(), json);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void RemoveCards(params string[] json)
        {
            RemoveCards(Assembly.GetCallingAssembly(), json);
        }

        private static void RemoveCards(Assembly caller, params string[] json)
        {
            foreach (string card in json)
            {
                try
                {
                    CallOperation operation = CallOperationMaker.CreateOperation<Card>(Operator.REMOVE, caller, legacyAPI: true, additionalInfo: new List<object> { card });
                    OperationManager.QueueOperation(operation);
                }
                catch (Exception ex)
                {
                    Nightly.FormatLogger("ERROR", "JSONLoaderShell", $"Failed to remove card using JSONLoader API: {ex}");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static CardInfo ParseCard(string json)
        {
            return ParseCard(Assembly.GetCallingAssembly(), json);
        }
        
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static List<CardInfo> ParseCards(params string[] json)
        {
            Assembly caller = Assembly.GetCallingAssembly();
            List<CardInfo> cards = new List<CardInfo>();
            foreach (string card in json)
            {
                cards.Add(ParseCard(caller, card));
            }
            return cards;
        }

        private static CardInfo ParseCard(Assembly caller, string json)
        {
            try
            {
                CallOperation operation = CallOperationMaker.CreateOperation<Card>(Operator.PARSE, caller, json, true);
                OperationResult<CardInfo> result = OperationManager.ExecuteOperation<CardInfo>(operation);
                return result.Success ? result.Result : null;
            }
            catch (Exception ex)
            {
                Nightly.FormatLogger("ERROR", "JSONLoaderShell", $"Failed to parse card using JSONLoader API: {ex}");
            }
            return null;
        }
    }
}
