using System.Collections.Generic;

namespace DESAFIO_MENU_DINAMICO.Entities {
    public class TreeNode<T> {
        public T Data { get; set; }
        public List<TreeNode<T>> Children { get; private set; }

        public TreeNode(T data) {
            Data = data;
            Children = new List<TreeNode<T>>();
        }

        public void AddChild(TreeNode<T> child) {
            Children.Add(child);
        }
    }
}
