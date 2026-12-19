<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { APIResponse, ContentStatus, InputError, Status, StatusActions, Visibility, Work } from '@/common/types';
  import { parseFromBodyString, parseParams, tidy, type Params } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const route = useRoute();
  const router = useRouter();

  const props = defineProps<{
    dataSpaceHandle: string,
    dataSpaceName: string,
    dataSpaceVisibility: Visibility,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const workResponse = ref<APIResponse<Work>>({});
  const inputTitle = ref<string>('');
  const inputBody = ref<string>('');
  const inputVisibility = ref<Visibility>(props.dataSpaceVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputPublishedAtNz = ref<string>('');

  watch([() => route.params.spaceId, () => route.params.workId], (params: Params) => fetchWork(parseParams(params)), { immediate: true });

  async function fetchWork(params: string[]) {
    const input = `spaces/${params[0]}/works/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Work) => {
            workResponse.value = { data: value };
            inputTitle.value = value.title;
            inputBody.value = parseFromBodyString(`<article>${value.body}</article>`);
            inputVisibility.value = value.visibility;
            inputStatus.value = value.status;
            inputPublishedAtNz.value = value.publishedAtNz ?? '';
          });
      },
    }

    apiFetchAuthenticated({ input, statusActions });
  }

  function noChange(): boolean {
    if (workResponse.value.data === undefined) {
      return true;
    } else if (tidy(inputTitle.value) !== '' && tidy(inputTitle.value) !== workResponse.value.data.title) {
      return false;
    } else if (tidy(inputBody.value) !== '' && markdownArticleToHtmlArticle(inputBody.value) !== workResponse.value.data.body) {
      return false;
    } else if (inputVisibility.value !== workResponse.value.data.visibility) {
      return false;
    } else if (inputStatus.value !== workResponse.value.data.status) {
      return false;
    } else if (inputPublishedAtNz.value !== (workResponse.value.data.publishedAtNz ?? '')) {
      return false;
    }

    return true;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchWork() {
    if (workResponse.value.data === undefined) {
      return;
    }

    emit('update-errors', []);

    if (tidy(inputTitle.value) === '') {
      emit('update-errors', [{ id: 'title', message: 'Title is required' }]);

      return;
    }

    if (noChange()) {
      emit('update-errors', [{ id: 'article', message: 'Work has not been modified' }]);

      return;
    }

    const input = `spaces/${route.params.spaceId}/works/${route.params.workId}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
          response?.json()
            .then((value: Work) => {
              router.push({ name: 'SpaceWork', params: { spaceId: props.dataSpaceHandle, workId: value.handle } });
            });
      }
    }
    
    const body = new FormData();

    if (tidy(inputTitle.value) !== workResponse.value.data.title) {
      body.append('title', tidy(inputTitle.value));
    }

    if (markdownArticleToHtmlArticle(inputBody.value) !== workResponse.value.data.body) {
      body.append('body', markdownArticleToHtmlArticle(inputBody.value));
    }

    if (inputVisibility.value !== workResponse.value.data.visibility) {
      body.append('visibility', inputVisibility.value);
    }

    if (inputStatus.value !== workResponse.value.data.status) {
      body.append('status', inputStatus.value);
    }

    if (inputPublishedAtNz.value !== (workResponse.value.data.publishedAtNz ?? '')) {
      body.append('publishedAtNz', inputPublishedAtNz.value);
    }

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-works" role="tabpanel" aria-labelledby="tab-works">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceWorks', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all works by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Edit Work</h2>
    </header>

    <template v-if="workResponse === null">
      <p role="status" class="visually-hidden" aria-live="polite">Please wait while the work information is fetched.</p>
                
      <progress max="100">Fetching work...</progress>
    </template>

    <template v-if="workResponse.error !== undefined">
      <p>
        {{ workResponse.error.body }}
      </p>
    </template>

    <template v-if="workResponse.data !== undefined">
      <form @submit.prevent="patchWork" :action="`/api/spaces/${route.params.spaceId}/works/${route.params.postId}`" method="POST" novalidate>
        <InputText
          v-model="inputTitle"
          label="Title"
          name="title"
          id="title"
          :maxlength="256"
          :required="true"
          help="The name of your work"
          :error="getError('title')" />

        <InputTextArea
          v-model="inputBody"
          type="Work"
          label="Description"
          name="body"
          id="body"
          :maxLength="512"
          :error="getError('body')" />

        <VisibilitySelect v-model="inputVisibility" :public-disabled="dataSpaceVisibility !== 'Public'" />

        <StatusSelect v-model="inputStatus" :archive-active="false" />

        <InputText
          v-model="inputPublishedAtNz"
          type="datetime-local"
          label="Date & Time (NZ)"
          name="publishedAtNz"
          id="publishedAtNz"
          help="Work publication date, if any. Works published in the future will not be visible until the scheduled time."
          :error="getError('publishedAtNz')" />

        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
