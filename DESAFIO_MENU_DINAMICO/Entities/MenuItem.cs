namespace DESAFIO_MENU_DINAMICO.Entities {
    public class MenuItem {
        public int Id { get; private set; }
        public string Text { get; private set; }
        public string Route { get; private set; }

        public MenuItem(int id, string text, string route) {
            Id = id;
            Text = text;
            Route = route;
        }

        public override string ToString() {
            return $"{Text} ({(string.IsNullOrEmpty(Route) ? "null" : Route)})";
        }
    }
}
