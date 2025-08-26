using DESAFIO_MENU_DINAMICO.Entities;
using System;

namespace DESAFIO_MENU_DINAMICO {
    public class GenericTree<T> {
        public TreeNode<T> Root { get; private set; }

        public GenericTree(TreeNode<T> root) {
            Root = root;
        }

        public void PrintTree(TreeNode<T> node, int level = 0) {
            Console.WriteLine(new string(' ', level * 4) + node.Data);

            foreach(var child in node.Children) {
                PrintTree(child, level + 1);
            }
        }
    }
}
