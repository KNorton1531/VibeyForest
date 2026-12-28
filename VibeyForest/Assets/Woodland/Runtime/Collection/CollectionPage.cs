using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Press Tab to open the collection books. Each group of collectables has its own book.
public sealed class CollectionPage : MonoBehaviour
{
    public ForestWalker walker;
    public CollectionLog log;
    [Min(.05f)] public float turnSeconds = .4f;

    const float CoverEdge = 10;
    const float TabHeight = 30;
    const float FooterHeight = 34;
    const float BookWidth = BookDrawing.PageWidth * 2 + CoverEdge * 2;
    const float BookHeight = BookDrawing.PageHeight + CoverEdge * 2;
    const float FullHeight = TabHeight + BookHeight + FooterHeight;

    List<CollectionBook> books;
    CollectionBook book;
    bool open;
    // Two pages show at once, so spread 0 is pages 0 and 1.
    int spread;
    int nextSpread;
    bool turning;
    float turned;

    // To add a book, write a class like BugPages and add its book here.
    void MakeBooks()
    {
        books = new List<CollectionBook>();
        books.Add(BugPages.Make());
        books.Add(BonePages.Make());
        book = books[0];
        spread = 0;
        turning = false;
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null || walker.testing)
        {
            return;
        }
        if (!open)
        {
            if (keys.tabKey.wasPressedThisFrame && walker.CanInteract)
            {
                Open();
            }
            return;
        }
        if (keys.f1Key.wasPressedThisFrame)
        {
            // The F1 panel is opening and takes over the mouse, so just put the book away.
            open = false;
            return;
        }
        if (keys.tabKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (turning)
        {
            turned += Time.deltaTime / turnSeconds;
            if (turned >= 1)
            {
                spread = nextSpread;
                turning = false;
            }
        }
        if (keys.dKey.wasPressedThisFrame || keys.rightArrowKey.wasPressedThisFrame)
        {
            TurnTo(spread + 1);
        }
        else if (keys.aKey.wasPressedThisFrame || keys.leftArrowKey.wasPressedThisFrame)
        {
            TurnTo(spread - 1);
        }
        else if (keys.qKey.wasPressedThisFrame)
        {
            NextTab();
        }
    }

    void Open()
    {
        if (books == null)
        {
            MakeBooks();
        }
        open = true;
        // Stops walking and shows the mouse pointer.
        walker.SetMenu(true);
    }

    void Close()
    {
        open = false;
        walker.SetMenu(false);
    }

    void TurnTo(int newSpread)
    {
        if (turning || newSpread == spread || newSpread < 0 || newSpread >= book.SpreadCount)
        {
            return;
        }
        nextSpread = newSpread;
        turned = 0;
        turning = true;
    }

    void NextTab()
    {
        int next = book.tabs.IndexOf(CurrentTab()) + 1;
        if (next >= book.tabs.Count)
        {
            next = 0;
        }
        TurnTo(book.tabs[next].firstPage / 2);
    }

    // Changes as soon as the page starts turning.
    BookTab CurrentTab()
    {
        int current = spread;
        if (turning)
        {
            current = nextSpread;
        }
        return book.pages[current * 2].tab;
    }

    void ChangeBook(CollectionBook newBook)
    {
        if (newBook != book)
        {
            book = newBook;
            spread = 0;
            turning = false;
        }
    }

    void OnGUI()
    {
        if (!open)
        {
            return;
        }
        // Sit in front of the other boxes and the centre dot, but behind the fade when sleeping.
        GUI.depth = -5;
        float scale = Mathf.Min(GameHud.Scale(), Screen.width / (BookWidth + 30));
        scale = Mathf.Min(scale, Screen.height / (FullHeight + 30));
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        float left = (Screen.width / scale - BookWidth) * .5f;
        float top = (Screen.height / scale - FullHeight) * .5f;
        Rect cover = new(left, top + TabHeight, BookWidth, BookHeight);

        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Fill(new Rect(0, 0, Screen.width / scale, Screen.height / scale), Color.black, .5f);
        }
        // The tabs are drawn first, so their bottom edge tucks in behind the cover.
        TabRow(cover);
        if (Event.current.type == EventType.Repaint)
        {
            BookDrawing.Cover(cover, book.cover);
            DrawPages(cover);
        }
        PageCorners(cover);
        BookRow(cover);
        GUI.matrix = oldMatrix;
    }

    void TabRow(Rect cover)
    {
        const float smallestWidth = 120;
        BookTab current = CurrentTab();
        float x = cover.x + 20;
        for (int i = 0; i < book.tabs.Count; i++)
        {
            BookTab tab = book.tabs[i];
            string text = tab.Title(log) + "   " + CountText(tab);
            // Long names get a wider tab.
            float width = Mathf.Max(smallestWidth, GameHud.TextWidth(text, 13) + 24);
            Rect area = new(x, cover.y - TabHeight + BookDrawing.TabTuck, width, TabHeight);
            x += width + 6;
            if (tab == current)
            {
                // The open tab stands taller.
                area.y -= 6;
                area.height += 6;
            }
            if (Event.current.type == EventType.Repaint)
            {
                BookDrawing.Tab(area, text, tab.colour, tab == current);
            }
            if (GUI.Button(area, GUIContent.none, GUIStyle.none))
            {
                TurnTo(tab.firstPage / 2);
            }
        }
        Rect close = new(cover.xMax - 50, cover.y - TabHeight + BookDrawing.TabTuck, 30, TabHeight);
        if (Event.current.type == EventType.Repaint)
        {
            BookDrawing.Tab(close, "X", GameHud.Cream, true);
        }
        if (GUI.Button(close, GUIContent.none, GUIStyle.none))
        {
            Close();
        }
    }

    void PageCorners(Rect cover)
    {
        // Fits in the strip below the cards.
        const float width = 60;
        const float height = 24;
        float y = cover.yMax - CoverEdge - height;
        Rect back = new(cover.x + CoverEdge, y, width, height);
        Rect forward = new(cover.xMax - CoverEdge - width, y, width, height);
        if (Event.current.type == EventType.Repaint && !turning)
        {
            if (spread > 0)
            {
                BookDrawing.Arrow(back, -1);
            }
            if (spread < book.SpreadCount - 1)
            {
                BookDrawing.Arrow(forward, 1);
            }
        }
        if (GUI.Button(back, GUIContent.none, GUIStyle.none))
        {
            TurnTo(spread - 1);
        }
        if (GUI.Button(forward, GUIContent.none, GUIStyle.none))
        {
            TurnTo(spread + 1);
        }
    }

    // Every book, along the bottom. Click one to read it.
    void BookRow(Rect cover)
    {
        const float width = 130;
        for (int i = 0; i < books.Count; i++)
        {
            CollectionBook other = books[i];
            Rect area = new(cover.x + i * (width + 6), cover.yMax + 10, width, 24);
            if (Event.current.type == EventType.Repaint)
            {
                // A null tab counts the whole book.
                string text = other.title + "   " + CountText(other, null);
                GameHud.Panel(area, 1);
                Color colour = GameHud.Muted;
                if (other == book)
                {
                    colour = GameHud.Accent;
                }
                GameHud.Text(area, text, 12, colour, 1, TextAnchor.MiddleCenter);
            }
            if (GUI.Button(area, GUIContent.none, GUIStyle.none))
            {
                ChangeBook(other);
            }
        }
        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Text(new Rect(cover.xMax - 320, cover.yMax + 10, 320, 24),
                "A / D  Turn page     Q  Next tab     Tab  Close", 12, GameHud.Cream, 1, TextAnchor.MiddleRight);
        }
    }

    string CountText(BookTab tab)
    {
        return CountText(book, tab);
    }

    string CountText(CollectionBook counted, BookTab tab)
    {
        int found = 0;
        int total = 0;
        foreach (BookPage page in counted.pages)
        {
            if (tab != null && page.tab != tab)
            {
                continue;
            }
            foreach (BookEntry entry in page.entries)
            {
                total++;
                if (log.Find(entry.id) != null)
                {
                    found++;
                }
            }
        }
        return found + " / " + total;
    }

    void DrawPages(Rect cover)
    {
        if (!turning)
        {
            DrawPage(cover, spread * 2);
            DrawPage(cover, spread * 2 + 1);
            return;
        }

        int oldLeft = spread * 2;
        int oldRight = oldLeft + 1;
        int newLeft = nextSpread * 2;
        int newRight = newLeft + 1;
        // The turning page gets thinner until it stands straight up, then wider on the other side.
        float width = Mathf.Max(.02f, Mathf.Abs(Mathf.Cos(turned * Mathf.PI)));
        bool firstHalf = turned < .5f;
        if (nextSpread > spread)
        {
            DrawPage(cover, oldLeft);
            DrawPage(cover, newRight);
            if (firstHalf)
            {
                DrawTurningPage(cover, oldRight, width);
            }
            else
            {
                DrawTurningPage(cover, newLeft, width);
            }
        }
        else
        {
            DrawPage(cover, newLeft);
            DrawPage(cover, oldRight);
            if (firstHalf)
            {
                DrawTurningPage(cover, oldLeft, width);
            }
            else
            {
                DrawTurningPage(cover, newRight, width);
            }
        }
    }

    // Squashes a page towards the middle of the book.
    void DrawTurningPage(Rect cover, int index, float width)
    {
        Matrix4x4 oldMatrix = GUI.matrix;
        Vector3 middle = new(cover.center.x, 0, 0);
        GUI.matrix = oldMatrix * Matrix4x4.Translate(middle) * Matrix4x4.Scale(new Vector3(width, 1, 1))
            * Matrix4x4.Translate(-middle);
        DrawPage(cover, index);
        // Darker while it stands up, away from the light.
        GameHud.Fill(PageArea(cover, index), Color.black, (1 - width) * .35f);
        GUI.matrix = oldMatrix;
    }

    void DrawPage(Rect cover, int index)
    {
        BookPage page = null;
        // The last page on the right can be missing.
        if (index < book.pages.Count)
        {
            page = book.pages[index];
        }
        BookDrawing.Page(PageArea(cover, index), page, index + 1, index % 2 == 0, log);
    }

    static Rect PageArea(Rect cover, int index)
    {
        float x = cover.x + CoverEdge;
        if (index % 2 == 1)
        {
            x += BookDrawing.PageWidth;
        }
        return new Rect(x, cover.y + CoverEdge, BookDrawing.PageWidth, BookDrawing.PageHeight);
    }

    void OnDisable()
    {
        if (open && walker != null)
        {
            Close();
        }
    }

    // Pictures made from code stay in memory until they are destroyed.
    void OnDestroy()
    {
        if (books == null)
        {
            return;
        }
        foreach (CollectionBook made in books)
        {
            foreach (BookPage page in made.pages)
            {
                foreach (BookEntry entry in page.entries)
                {
                    Destroy(entry.picture);
                    // Only bones have one of these.
                    if (entry.placed != null)
                    {
                        Destroy(entry.placed);
                    }
                }
            }
        }
    }
}
