import { tidy } from "../utils";
import { markdownParagraphToHtmlParagraph } from "./markdownParagraphToHtmlParagraph";

export const ASTERISK = '\uE000';

export function markdownArticleToHtmlArticle(markdownBody: string): string {
  let result = '';

  const markdownLines = markdownBody
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('\\\\', '&bsol;')
    .replaceAll('\\*', '&ast;')
    .split('\n');

  const markdownParagraphs: string[][] = [];

  let markdownParagraph: string[] = [];

  markdownLines.forEach(markdownLine => {
    const tidiedMarkdownLine = tidy(markdownLine);

    if (tidiedMarkdownLine.length > 0) {
      markdownParagraph.push(tidiedMarkdownLine);
    } else {
      if (markdownParagraph.length > 0) {
        markdownParagraphs.push(markdownParagraph);
      }

      markdownParagraph = [];
    }
  });

  if (markdownParagraph.length > 0) {
    markdownParagraphs.push(markdownParagraph);
  }

  markdownParagraphs.forEach(markParagraph => {
    result += markdownParagraphToHtmlParagraph(markParagraph);
  });

  return result.replaceAll(ASTERISK, '*');
}
