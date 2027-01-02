<script setup lang="ts">
  import { onMounted, ref } from 'vue';
  import { apiFetch } from '@/common/apiFetch';
  import { defaultFilters, getSearchParameters, type Filters } from '@/common/filters';
  import { store } from '@/common/store';
  import type { Content, Note, SearchParameter, StatusActions } from '@/common/types';
  import { updateContent } from '@/common/utils';
  import ContentArticle from '@/components/ui/ContentArticle.vue';
  import FilterRadios from '@/components/ui/FilterRadios.vue';

  const props = defineProps<{
    dataNotes: Note[] | null,
  }>();

  const emit = defineEmits<{
    'update-notes': [newNotes: Note[]],
  }>();

  const filters = ref<Filters>({ ...defaultFilters });
  const currentSearchParameters = ref<SearchParameter[]>([]);
  const hasMore = ref<boolean>(true);

  onMounted(() => {
    if (props.dataNotes === null) {
      const input = 'notes';

      const statusActions: StatusActions = {
        200: (response?: Response) => {
          response?.json()
            .then((value: Note[]) => {
              emit('update-notes', value);
            });
        }
      }

      apiFetch({ input, statusActions });
    }
  });

  function getNotes() {
    const input = 'notes';

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Note[]) => {
            if (value.length < 10) {
              hasMore.value = false;
            }

            emit('update-notes', value);
          });
      }
    }

    currentSearchParameters.value = getSearchParameters(filters.value);

    apiFetch({ input, statusActions, searchParameters: currentSearchParameters.value });
  }

  function getMoreNotes() {
    const lastNote = props.dataNotes?.[props.dataNotes.length - 1];

    if (lastNote !== undefined) {
      const input = 'notes';

      const statusActions: StatusActions = {
        200: (response?: Response) => {
          response?.json()
            .then((value: Note[]) => {
              if (value.length < 2) {
                hasMore.value = false;
              }

              emit('update-notes', [...(props.dataNotes ?? []), ...value]);
            });
        }
      }

      const searchParameters = [...currentSearchParameters.value];

      searchParameters.push({ key: 'lastPublishedAtNz', value: lastNote.publishedAtNz });
      searchParameters.push({ key: 'lastNoteId', value: lastNote.id });

      apiFetch({ input, statusActions, searchParameters });
    }
  }
</script>

<template>
  <section id="panel-notes" role="tabpanel" aria-labelledby="tab-notes">
    <header>
      <h2>Notes</h2>

      <template v-if="store.account.isAuthenticated === true">
        <nav v-if="(store.account.profiles ?? []).length > 1" aria-label="Note creation options">
          <button popovertarget="create-note-menu">
            + Create Note
          </button>
          <menu popover="auto" id="create-note-menu">
            <li v-for="profile in store.account.profiles ?? []" :key="'profile' + profile.id">
              <RouterLink v-if="profile.type === 'User'" :to="{ name: 'UserNoteCreate', params: { userId: profile.handle } }">{{profile.name}} Note</RouterLink>
              <RouterLink v-else :to="{ name: 'SpaceNoteCreate', params: { spaceId: profile.handle } }">{{profile.name}} Note</RouterLink>
            </li>
          </menu>
        </nav>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'User'" :to="{ name: 'UserNoteCreate', params: { userId: store.account.profiles[0].handle } }">+ Create Note</RouterLink>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'Space'" :to="{ name: 'SpaceNoteCreate', params: { spaceId: store.account.profiles[0].handle } }">+ Create Note</RouterLink>
      </template>
    </header>

    <search role="search" v-if="store.account.isAuthenticated === true">
      <details>
        <summary>Filter Options</summary>

        <form @submit.prevent="getNotes" action="/api/notes" method="GET" novalidate>
          <FilterRadios v-model="filters" content-type="Note" />

          <button type="submit">Apply Filters</button>
          <button type="reset">Clear Filters</button>
        </form>
      </details>
    </search>

    <ul role="list" v-if="dataNotes !== null">
      <li v-for="(note, index) in dataNotes" :key="'note' + note.id">
        <ContentArticle :content="note" content-type="Note" :index="index" :show-profile="true" @update-content="(newNote: Content) => updateContent(note, newNote)" />
      </li>
    </ul>

    <p v-else>There are not any notes</p>

    <footer>
      <button type="button" aria-controls="panel-notes" v-if="dataNotes !== null && hasMore" @click="() => getMoreNotes()">More</button>
    </footer>
  </section>
</template>
