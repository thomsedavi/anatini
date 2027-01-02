<script setup lang="ts">
  import { ref, onMounted, onUnmounted } from 'vue';
  import { useRouter } from 'vue-router';
  import { apiFetch, apiFetchAuthenticated } from '@/common/apiFetch';
  import { store } from '@/common/store';
  import type { Account, StatusActions } from '@/common/types';
  import { pascalToKebab } from './common/utils';

  const router = useRouter();

  const dropdownRef = ref<Node | null>(null);
  const isFetching = ref<boolean>(false);
  const isShowing = ref<string[]>([]);

  const handleClickOutside = (event: PointerEvent) => {
    if (dropdownRef.value === null || isShowing.value.length === 0) {
      return;
    } else if (dropdownRef.value && !dropdownRef.value.contains(event.target as Node)) {
      isShowing.value = [];
    }
  }

  onMounted(() => {
    document.addEventListener('click', handleClickOutside);

    isFetching.value = true;

    const input = 'authentication/is-authenticated';

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Account) => {
            if (value.activeProfile?.id !== undefined) {
              window.localStorage.setItem('app.active_profile_id', value.activeProfile.id);
            }

            store.account = value;
          })
          .catch(() => {
            store.account.isAuthenticated = false;
          });
      }
    };

    const onfinally = () => {
      isFetching.value = false;
    };

    apiFetch({ input, statusActions, onfinally });
  });

  onUnmounted(() => {
    document.removeEventListener('click', handleClickOutside)
  })

  async function signOut() {
    const input = 'authentication/sign-out';

    const statusActions: StatusActions = {
      204: () => {
        store.account = { isAuthenticated: false, isTrusted: null, profiles: null, accountId: null, activeProfile: null };
      },
      400: () => {
        store.account = { isAuthenticated: false, isTrusted: null, profiles: null, accountId: null, activeProfile: null };
      },
      401: () => {
        store.account = { isAuthenticated: false, isTrusted: null, profiles: null, accountId: null, activeProfile: null };
      }
    };

    const init = { method: "POST" };

    const onfinally = () => {
      isShowing.value = [];
      router.replace({ path: '/' });
    }

    await apiFetchAuthenticated({ input, statusActions, init, onfinally });
  }

  function toggleShow(show: string) {
    if (show === 'main' && isShowing.value.includes('main')) {
      isShowing.value = [];
      return;
    }

    const index = isShowing.value.indexOf(show);
  
    if (index === -1) {
      isShowing.value.push(show);
    } else {
      isShowing.value.splice(index, 1);
    }
  }
</script>

<template>
  <template v-if="store.account.isAuthenticated !== null">
    <a href="#main" id="skip">Skip to main content</a>

    <header role="banner">
      <nav role="navigation" aria-label="Main">
        <RouterLink to="/"><strong>ANATIA</strong></RouterLink>
        <button 
          type="button" 
          :aria-expanded="isShowing.includes('main')" 
          aria-controls="main-dropdown"
          @click.stop="toggleShow('main')"
          aria-label="Open main menu"
        >
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" width="1em" height="1em" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false">
            <path d="M3 6h18M3 12h18M3 18h18" />
          </svg>
        </button>
        <ul id="main-dropdown" ref="dropdownRef" role="list" :hidden="!isShowing.includes('main')">
          <li><RouterLink to="/about" @click="isShowing = []">About</RouterLink></li>

          <li id="account-list" v-if="store.account.isAuthenticated === true">
            <strong id="account">Account</strong>
            <ul aria-labelledby="account" role="list">
              <li>
                <RouterLink to="/account" @click="isShowing = []">Settings</RouterLink>
              </li>
              <li v-for="profile in store.account.profiles ?? []" :key="'profile' + profile.id">
                <RouterLink :to="{ name: profile.type, params: { [`${pascalToKebab(profile.type)}Id`]: profile.handle }}" @click="isShowing = []">{{ profile.name }} Profile</RouterLink>
              </li>
            </ul>
          </li>

          <li id="spaces-list" v-if="store.account.profiles !== null">
            <button 
              type="button" 
              :aria-expanded="isShowing.includes('spaces')" 
              aria-controls="spaces-dropdown"
              @click="toggleShow('spaces')"
            >
              Spaces
            </button>
          
            <ul id="spaces-dropdown" role="list" :hidden="!isShowing.includes('spaces')">
              <li v-for="profile in store.account.profiles" :key="'profileEdit' + profile.id">
                <strong id="profile-tech-heading">{{ profile.name }}</strong>
                <ul aria-labelledby="profile-tech-heading" role="list">
                  <li>
                    <RouterLink :to="`/${pascalToKebab(profile.type)}s/${profile.handle}/edit`" @click="isShowing = []">Settings</RouterLink>
                  </li>
                </ul>
              </li>
            </ul>
          </li>
          <template v-if="store.account.isAuthenticated === null || store.account.isAuthenticated === false">
            <li id="sign-up"><RouterLink to="/sign-up" @click="isShowing = []">Sign Up</RouterLink></li>
            <li id="sign-in"><RouterLink to="/sign-in" @click="isShowing = []">Sign In</RouterLink></li>
          </template>
          <template v-else>
            <li id="sign-out"><RouterLink to="/" @click.prevent="signOut">Sign Out</RouterLink></li>
          </template>
        </ul>
      </nav>
    </header>

    <RouterView />
  </template>
  <template v-else>
    <p>...</p>
  </template>
</template>
