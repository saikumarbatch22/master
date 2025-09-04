using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace master
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /*
             * What Are Master Pages?
Master pages act as templates that define the common structure and appearance for 
            multiple content pages. They typically include:
- Header and footer sections
- Navigation menus
- Branding elements (logos, colors, fonts)
- Scripts and stylesheets
Instead of repeating these elements on every page, developers use a master page 
            to centralize them.

🧩 Key Concepts
- ContentPlaceHolder: A placeholder in the master page where content pages can inject
            their unique content.
- Content Page: A page that uses the master page and fills in the placeholders with
            specific content.
- Inheritance: Content pages inherit the layout and design from the master page,
            ensuring consistency.

⚙️ How It Works (ASP.NET Example)
In ASP.NET, a master page might look like this:
<!-- MasterPage.master -->
<html>
<head>
    <title>My Site</title>
</head>
<body>
    <header>My Site Header</header>
    <nav>Navigation Links</nav>
    <asp:ContentPlaceHolder ID="MainContent" runat="server" />
    <footer>My Site Footer</footer>
</body>
</html>


And a content page would look like:
<!-- Home.aspx -->
<%@ Page MasterPageFile="~/MasterPage.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Welcome to the Home Page</h1>
</asp:Content>



🎯 Benefits
- Consistency: Uniform look and feel across all pages.
- Maintainability: Update layout in one place instead of many.
- Efficiency: Reduces code duplication and speeds up development.

🛠️ Use in Other Frameworks
- React/Angular: Use layout components or higher-order components to mimic master page behavior.
- PHP: Use include() or templating engines like Blade (Laravel) or Twig (Symfony).
- Static Site Generators: Use layout templates (e.g., in Jekyll or Hugo).


A Master Page in ASP.NET is like a blueprint for your website’s layout. 
            It allows you to define a
            consistent structure—such as headers, footers, navigation menus, 
            and branding elements—that can be shared across multiple content pages.
            Think of it as a reusable template that keeps your site looking uniform and professional.
🧩 Key Concepts of Master Pages
- Layout Consistency: You define common UI elements once in the master page, and they 
            automatically appear on all associated content pages.
- ContentPlaceHolder: This is a special tag in the master page where individual pages 
            inject their unique content.
- Content Pages: These pages use the master page and fill in the placeholders with 
            page-specific content.
🛠️ Example
MasterPage.master
<!DOCTYPE html>
<html>
<head>
    <title>My Site</title>
</head>
<body>
    <header>
        <h1>Welcome to BSS Learn Center</h1>
    </header>
    <nav>
        <!-- Navigation links -->
    </nav>
    <main>
        <asp:ContentPlaceHolder ID="MainContent" runat="server" />
    </main>
    <footer>
        <p>&copy; 2025 Sai's Learning Hub</p>
    </footer>
</body>
</html>


Default.aspx
<%@ Page Title="Home" MasterPageFile="~/MasterPage.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Home Page</h2>
    <p>This is the main content for the home page.</p>
</asp:Content>


🚀 Benefits for You, Sai
- Efficient Branding: Perfect for your BSS Learn Center—design once, apply everywhere.
- Easy Updates: Change the master page and all linked pages update automatically.
- Cleaner Code: Keeps your content pages focused on what’s unique, not repetitive layout code.



            ASP.NET Web Forms
- Architecture: Page-centric, event-driven model with .aspx files and code-behind (.aspx.cs).
- UI Development: Drag-and-drop controls, visual designer support.
- State Management: Heavy reliance on ViewState, which can bloat page size.
- Code Separation: UI and logic are split into markup and code-behind files.
- Learning Curve: Easier for developers coming from Windows Forms or desktop apps.
- Performance: Can be slower due to complex page lifecycle and ViewState overhead.
- Use Case: Legacy enterprise apps, rapid prototyping with visual tools.

🧩 Razor Pages (ASP.NET Core)
- Architecture: Page-focused, but cleaner and more modular. Uses .cshtml files with inline or code-behind logic.
- UI Development: HTML + Razor syntax (@{}), no drag-and-drop—more control and clarity.
- State Management: Leaner, with better support for RESTful patterns and stateless design.
- Code Separation: Logic and markup can coexist or be split into .cshtml.cs files.
- Learning Curve: Friendly for web developers familiar with HTML, CSS, and MVC concepts.
- Performance: Faster and more scalable due to simplified request handling and no ViewState.
- Use Case: Modern web apps, educational platforms, performance-critical systems.

🔍 Summary Table
| Feature | Web Forms | Razor Pages | 
| File Types | .aspx, .aspx.cs | .cshtml, .cshtml.cs | 
| Design Style | Visual, event-driven | Code-focused, MVC-inspired | 
| State Management | ViewState | Minimal, stateless | 
| Performance | Moderate to slow | Fast and lightweight | 
| Ideal For | Legacy apps, desktop devs | Modern web dev, learners | 





             */

        }
    }
}