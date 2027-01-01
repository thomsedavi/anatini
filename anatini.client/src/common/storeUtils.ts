import { store } from "./store";
import type { ProfileType } from "./types";

export function isOwner(profileType: ProfileType, profileId: string): boolean {
    return (store.account.profiles?.filter(profile => profile.type === profileType && profile.id === profileId).length ?? 0) !== 0;
}
