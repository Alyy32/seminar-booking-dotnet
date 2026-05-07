(() => {
  const storageKey = "theme";
  const root = document.documentElement;
  const toggle = document.getElementById("themeToggle");
  const toggleText = document.getElementById("themeToggleText");

  const applyTheme = (theme) => {
    root.setAttribute("data-theme", theme);
    if (toggleText) {
      toggleText.textContent = theme === "dark" ? "Clair" : "Sombre";
    }
  };

  const storedTheme = localStorage.getItem(storageKey);
  const prefersDark = window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches;
  const initialTheme = storedTheme || (prefersDark ? "dark" : "light");
  applyTheme(initialTheme);

  if (toggle) {
    toggle.addEventListener("click", () => {
      const nextTheme = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
      localStorage.setItem(storageKey, nextTheme);
      applyTheme(nextTheme);
    });
  }
})();
