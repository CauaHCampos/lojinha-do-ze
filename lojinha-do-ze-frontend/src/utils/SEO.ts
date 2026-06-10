export function changePageTitle(title: string) {
  if (typeof window !== "undefined") {
    document.title = `${title} | Lojinha do Zé`;
  }
}
