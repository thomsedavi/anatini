<script setup lang="ts">
  import { nextTick, onMounted, ref, watch } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import type { APIResponse, Space, InputError, Note, Status, StatusActions, Tab } from '@/common/types';
  import { getTabIndex, parseParams, type Params } from '@/common/utils';
  import TabButton from '@/components/ui/TabButton.vue';

  const route = useRoute();
  const router = useRouter();

  const spaceResponse = ref<APIResponse<Space>>({});
  const notes = ref<Note[] | null>(null);
  const tabIndex = ref<number>(-1);
  const inputName = ref<string>('');
  const inputErrors = ref<InputError[]>([]);
  const status = ref<Status>('idle');
  const errorSectionRef = ref<HTMLElement | null>(null);

  const tabs: Tab[] = [
    { id: 'notes', text: 'Notes', name: 'SpaceEditNotes', childNames: ['SpaceEditNoteCreate', 'SpaceEditNoteEdit'] },
    { id: 'public', text: 'Display', name: 'SpaceEditDisplay' },
  ];

  const tabRefs = ref<HTMLButtonElement[]>([]);

  onMounted(() => {
    tabIndex.value = tabs.findIndex(tab => tab.name === route.name || tab.childNames?.includes(route.name));
  });

  watch([() => route.params.spaceId], (params: Params) => fetchSpace(parseParams(params)), { immediate: true });

  async function fetchSpace(params: string[]) {
    const input = `spaces/${params[0]}/edit`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Space) => {
            spaceResponse.value = { data: value };
            inputName.value = value.name;
          })
          .catch(() => {
            spaceResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching your space, please reload the page' }};
          });
      },
      401: () => {
        router.replace({ path: '/sign-in', query: { redirect: `/spaces/${params[0]}/notes/create` } });
      },
      403: () => {
        spaceResponse.value = { error: { status: '403', heading: '403 Forbidden', body: 'No access to space' }};
      },
      404: () => {
        spaceResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Space not found' }};
      },
      500: () => {
        spaceResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching your account, please reload the page' }};
      }
    };

    apiFetchAuthenticated({ input, statusActions });
  };

  function getHeading(): string {
    if (spaceResponse.value.data === undefined && spaceResponse.value.error === undefined) {
      return 'Fetching...';
    } else if (spaceResponse.value.error !== undefined) {
      return spaceResponse.value.error.heading;
    } else if (spaceResponse.value.data !== undefined) {
      return 'Space Settings';
    } else {
      return 'Unknown Error';
    }
  }

  function handleKeyDown(event: KeyboardEvent, index: number): void {
    if (event.key === 'Tab') {
      return;
    }

    event.preventDefault();
    
    const newIndex = getTabIndex(event.key, index, tabs.length);

    if (newIndex !== undefined) {
      const tab = tabs[newIndex];

      if (tab !== undefined) {
        tabIndex.value = newIndex;

        router.push({ name: tab.name });
      
        nextTick(() => {
          tabRefs.value[newIndex]?.focus();
        });
      }
    }
  }

  function handleClickTab(index: number): void {
    const tab = tabs[index];

    if (tab !== undefined) {
      tabIndex.value = index;

      router.push({ name: tab.name });
      
      nextTick(() => {
        tabRefs.value[index]?.focus();
      });
    }
  }

  function handleUpdateName(newName: string): void {
    if (spaceResponse.value.data !== undefined) {
     spaceResponse.value.data.name = newName;
    }
  }

  function handleUpdateNotes(newNotes: Note[]): void {
    notes.value = newNotes;
  }

  function handleUpdateStatus(newStatus: Status): void {
    status.value = newStatus;
  }

  function handleUpdateErrors(newInputErrors: InputError[]): void {
    inputErrors.value = newInputErrors;

    if (newInputErrors.length > 0) {
      nextTick(() => {
        errorSectionRef.value?.focus();
      });
    }
  }
</script>

<template>
  <main role="main" id="main" tabindex="-1" :aria-busy="spaceResponse === null">
    <header>
      <h1 id="heading-main">{{ getHeading() }}</h1>
    </header>

    <section v-if="spaceResponse === null">
      <progress max="100">Fetching account...</progress>
    </section>

    <section v-if="spaceResponse.error !== undefined">
      <p>
        {{ spaceResponse.error.body }}
      </p>
    </section>

    <template v-if="spaceResponse.data !== undefined">
      <section id="errors" v-if="inputErrors.length > 0" ref="errorSectionRef" tabindex="-1" aria-live="assertive" aria-labelledby="heading-errors">
        <h2 id="heading-errors">There was a problem updating your account</h2>
        <ul role="list">
          <li v-for="error in inputErrors" :key="'error' + error.id">
            <a :href="'#input-' + error.id">{{ error.message }}</a>
          </li>
        </ul>
      </section>

      <ul role="tablist" aria-label="Settings Options">
        <TabButton v-for="(tab, index) in tabs"
          :key="tab.id"
          :selected="tabIndex === index"
          @click="() => handleClickTab(index)"
          @keydown="(event: KeyboardEvent) => handleKeyDown(event, index)"
          :text="tab.text"
          :id="tab.id"
          :add-button-ref="(el: HTMLButtonElement) => { tabRefs.push(el); }" />
      </ul>

      <RouterView v-slot="{ Component }">
        <component
          :is="Component"
          :data-space-id="spaceResponse.data.id"
          :data-notes="notes"
          :data-name="spaceResponse.data.name"
          :data-icon-image="spaceResponse.data.iconImage"
          :data-status="status"
          :data-input-errors="inputErrors"
          @update-name="handleUpdateName"
          @update-status="handleUpdateStatus"
          @update-notes="handleUpdateNotes"
          @update-errors="handleUpdateErrors"
        />
      </RouterView>
    </template>

    <p role="status" class="visually-hidden" aria-live="polite">{{ status === 'success' ? 'Created!' : undefined }}</p>
  </main>
</template>
