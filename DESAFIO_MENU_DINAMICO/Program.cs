using DESAFIO_MENU_DINAMICO.Entities;

namespace DESAFIO_MENU_DINAMICO {
    internal class Program {
        static void Main(string[] args) {
            string[] records = {
                "31,Site de investimentos,,",
                "33,Notícias,,31",
                "47,Nacionais,/noticias-nacionais,33",
                "49,Internacionais,/noticias-internacionais,33",
                "53,Economia,,31",
                "57,Bolsa de valores,,53",
                "61,Ações,/acoes,57",
                "65,Fundos imobiliários,/fii,57",
                "72,Indicadores,/indicadores,53",
                "75,Blog,/blog,53"
            };

            var tree = GenerateTree(records);
            tree.PrintTree(tree.Root);
        }

        public static GenericTree<MenuItem> GenerateTree(string[] records) {
            Dictionary<int, TreeNode<MenuItem>> nodesMap = new Dictionary<int, TreeNode<MenuItem>>();
            TreeNode<MenuItem> root = null;

            foreach(string record in records) {
                string[] fields = record.Split(',');
                int id = int.Parse(fields[0]);
                string text = fields[1];
                string route = string.IsNullOrWhiteSpace(fields[2]) ? null : fields[2];
                string parentIdField = fields.Length > 3 ? fields[3] : "";

                MenuItem menuItem = new MenuItem(id, text, route);
                TreeNode<MenuItem> node = new TreeNode<MenuItem>(menuItem);
                nodesMap[id] = node;

                if(string.IsNullOrEmpty(parentIdField)) {
                    root = node;
                }
                else {
                    int parentId = int.Parse(parentIdField);
                    nodesMap[parentId].AddChild(node);
                }
            }

            return new GenericTree<MenuItem>(root);
        }

    }
}