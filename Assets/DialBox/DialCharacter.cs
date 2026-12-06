using System.Collections.Generic;
using UnityEngine;

namespace Westhouse.DialBox
{

    [CreateAssetMenu(fileName = "New DialBox Character", menuName = "Scriptable Objects/DialCharacter")]
    public class DialCharacter : ScriptableObject
    {
        public string characterName;


        [SerializeField]
        private Expression[] expressions;

        public int ExpressionCount {get {return expressions == null ? 0 : expressions.Length;}}

        public Expression GetExpression(int index)
        {
            return expressions[index];
        }

        [System.Serializable]
        public struct Expression
        {
            public string name;
            public Sprite sprite;
        }
    }
}


