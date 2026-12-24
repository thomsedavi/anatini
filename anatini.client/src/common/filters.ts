import type { SearchParameter } from "./types";

export interface Filters {
  bookmarked: string;
  liked: string;
  hidden: string;
  ownerFollowed: string;
  ownerHidden: string;
}

export const defaultFilters: Filters = {
    bookmarked: 'all',
    liked: 'all',
    hidden: 'hide',
    ownerFollowed: 'all',
    ownerHidden: 'hide'
}

export function getSearchParameters(filters: Filters): SearchParameter[] {
    const currentSearchParameters: SearchParameter[] = [];

    if (filters.bookmarked !== 'all') {
      currentSearchParameters.push({ key: 'bookmarked', value: filters.bookmarked });
    }

    if (filters.liked !== 'all') {
      currentSearchParameters.push({ key: 'liked', value: filters.liked });
    }

    if (filters.hidden !== 'hide') {
      currentSearchParameters.push({ key: 'hidden', value: filters.hidden });
    }

    if (filters.ownerFollowed !== 'all') {
      currentSearchParameters.push({ key: 'ownerFollowed', value: filters.ownerFollowed });
    }

    if (filters.ownerHidden !== 'hide') {
      currentSearchParameters.push({ key: 'ownerHidden', value: filters.ownerHidden });
    }

    return currentSearchParameters;
  }
  