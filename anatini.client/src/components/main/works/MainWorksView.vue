<script setup lang="ts">
  import { onMounted, ref } from 'vue';
  import { apiFetch } from '@/common/apiFetch';
  import { defaultFilters, getSearchParameters, type Filters } from '@/common/filters';
  import { store } from '@/common/store';
  import type { Content, SearchParameter, StatusActions, Work } from '@/common/types';
  import { updateContent } from '@/common/utils';
  import ContentArticle from '@/components/ui/ContentArticle.vue';
  import FilterRadios from '@/components/ui/FilterRadios.vue';

  const props = defineProps<{
    dataWorks: Work[] | null,
  }>();

  const emit = defineEmits<{
    'update-works': [newWorks: Work[]],
  }>();

  const filters = ref<Filters>({ ...defaultFilters });
  const currentSearchParameters = ref<SearchParameter[]>([]);
  const hasMore = ref<boolean>(true);

  onMounted(() => {
    if (props.dataWorks === null) {
      const input = 'works';

      const statusActions: StatusActions = {
        200: (response?: Response) => {
          response?.json()
            .then((value: Work[]) => {
              emit('update-works', value);
            });
        }
      }

      apiFetch({ input, statusActions });
    }
  });

  function getWorks() {
    const input = 'works';

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Work[]) => {
            if (value.length < 10) {
              hasMore.value = false;
            }

            emit('update-works', value);
          });
      }
    }

    currentSearchParameters.value = getSearchParameters(filters.value);

    apiFetch({ input, statusActions, searchParameters: currentSearchParameters.value });
  }

  function getMoreWorks() {
    const lastWork = props.dataWorks?.[props.dataWorks.length - 1];

    if (lastWork !== undefined) {
      const input = 'works';

      const statusActions: StatusActions = {
        200: (response?: Response) => {
          response?.json()
            .then((value: Work[]) => {
              if (value.length < 2) {
                hasMore.value = false;
              }

              emit('update-works', [...(props.dataWorks ?? []), ...value]);
            });
        }
      }

      const searchParameters = [...currentSearchParameters.value];

      searchParameters.push({ key: 'lastTitle', value: lastWork.title });
      searchParameters.push({ key: 'lastWorkId', value: lastWork.id });

      apiFetch({ input, statusActions, searchParameters });
    }
  }
</script>

<template>
  <section id="panel-works" role="tabpanel" aria-labelledby="tab-works">
    <header>
      <h2>Work</h2>

      <template v-if="store.account.isAuthenticated === true">
        <nav v-if="(store.account.profiles ?? []).length > 1" aria-label="Work creation options">
          <button popovertarget="create-work-menu">
            + Create Work
          </button>
          <ul popover="auto" id="create-work-menu">
            <li v-for="profile in store.account.profiles ?? []" :key="'profile' + profile.id">
              <RouterLink v-if="profile.type === 'User'" :to="{ name: 'UserWorkCreate', params: { userId: profile.handle } }">{{profile.name}} Work</RouterLink>
              <RouterLink v-else :to="{ name: 'SpaceWorkCreate', params: { spaceId: profile.handle } }">{{profile.name}} Work</RouterLink>
            </li>
          </ul>
        </nav>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'User'" :to="{ name: 'UserWorkCreate', params: { userId: store.account.profiles[0].handle } }">+ Create Work</RouterLink>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'Space'" :to="{ name: 'SpaceWorkCreate', params: { spaceId: store.account.profiles[0].handle } }">+ Create Work</RouterLink>
      </template>
    </header>

    <search role="search" v-if="store.account.isAuthenticated === true">
      <details>
        <summary>Filter Options</summary>

        <form @submit.prevent="getWorks" action="/api/works" method="GET" novalidate>
          <FilterRadios v-model="filters" content-type="Work" />

          <button type="submit">Apply Filters</button>
          <button type="reset">Clear Filters</button>
        </form>
      </details>
    </search>

    <ul role="list" v-if="dataWorks !== null">
      <li v-for="(work, index) in dataWorks" :key="'work' + work.id">
        <ContentArticle :content="work" content-type="Work" :index="index" :show-profile="true" @update-content="(newWork: Content) => updateContent(work, newWork)" />
      </li>
    </ul>

    <p v-else>There are not any works</p>

    <footer>
      <button type="button" aria-controls="panel-works" v-if="dataWorks !== null && hasMore" @click="() => getMoreWorks()">More</button>
    </footer>
  </section>
</template>
