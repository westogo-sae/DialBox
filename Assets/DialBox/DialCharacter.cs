using UnityEngine;

namespace Westhouse.DialBox
{

    [CreateAssetMenu(fileName = "New DialBox Character", menuName = "DialBox/DialCharacter")]
    public class DialCharacter : ScriptableObject
    {
        /// <summary>
        /// The name of the character;
        /// </summary>
        public new string name;


        [SerializeField]
        private Expression[] expressions;


        /// <summary>
        /// The amount of expressions this character has
        /// </summary>
        public int ExpressionCount {get {return expressions == null ? 0 : expressions.Length;}}


        /// <returns>The Characters Expression at a given index</returns>
        public Expression GetExpression(int index)
        {
            return expressions[index];
        }

        [System.Serializable]
        public struct Expression
        {
            /// <summary>
            /// The name of the expression
            /// </summary>
            public string name;
            /// <summary>
            /// The Sprite of the expression
            /// </summary>
            public Sprite sprite;
        }
    }
}


