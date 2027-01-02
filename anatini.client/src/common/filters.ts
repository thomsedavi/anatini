import type { SearchParameter } from "./types";

export interface Filters {
  bookmarked: string;
  liked: string;
  hidden: string;
  profileFollowed: string;
  profileHidden: string;
}

export const defaultFilters: Filters = {
    bookmarked: 'all',
    liked: 'all',
    hidden: 'hide',
    profileFollowed: 'all',
    profileHidden: 'hide'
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

    if (filters.profileFollowed !== 'all') {
      currentSearchParameters.push({ key: 'profileFollowed', value: filters.profileFollowed });
    }

    if (filters.profileHidden !== 'hide') {
      currentSearchParameters.push({ key: 'profileHidden', value: filters.profileHidden });
    }

    return currentSearchParameters;
  }
  