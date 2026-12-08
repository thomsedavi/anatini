import { ASTERISK } from "./markdownArticleToHtmlArticle";

const REPLACEMENT_TAGS = [
  { asteriskCount: 3, openingTags: '<em><strong>', closingTags: '</strong></em>' },
  { asteriskCount: 2, openingTags: '<strong>', closingTags: '</strong>' },
  { asteriskCount: 1, openingTags: '<em>', closingTags: '</em>' }
];

function replaceAsterisks(text: string, replacementTags: {asteriskCount: number, openingTags: string, closingTags: string}[]): string {
  const replacementTag = replacementTags[0];

  if (replacementTag === undefined) {
    return text;
  }

  const regExp = new RegExp(`${'\\\*'.repeat(replacementTag.asteriskCount)}(?!\\\*)`, 'g');

  let execArrays = [...text.matchAll(regExp)];

  if (execArrays.length % 2 === 1) {
    execArrays = execArrays.slice(0, execArrays.length - 1);
  }

  const cleanedLineSegments: string[] = [text.substring(0, execArrays[0]?.index ?? text.length)];

  execArrays.forEach((execArray, index) => {
    cleanedLineSegments.push(text.substring(execArray.index + replacementTag.asteriskCount, execArrays[index + 1]?.index ?? text.length));
  });

  let result: string = '';

  cleanedLineSegments.forEach((lineSegment, index) => {
    if (index % 2 === 0) {
      result += lineSegment;
    } else {
      result += `${replacementTag.openingTags}${lineSegment.trim()}${replacementTag.closingTags}`;
    }
  });

  return replaceAsterisks(result, replacementTags.slice(1));
}

export function markdownSegmentToHtmlSegment(markdownSegment: string): string {
  return replaceAsterisks(markdownSegment, REPLACEMENT_TAGS).replace('*', ASTERISK);
}
