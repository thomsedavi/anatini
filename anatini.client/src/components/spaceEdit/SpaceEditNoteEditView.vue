<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { APIResponse, InputError, NoteEdit, Status, StatusActions, Visibility } from '@/common/types';
  import { parseFromBodyString, parseParams, tidy, type Params } from '@/common/utils';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const route = useRoute();

  const props = defineProps<{
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const noteResponse = ref<APIResponse<NoteEdit>>({});
  const inputArticle = ref<string>('');
  const inputVisibility = ref<Visibility>('Public');

  watch([() => route.params.spaceId, () => route.params.noteId], (params: Params) => fetchNote(parseParams(params)), { immediate: true });

  async function fetchNote(params: string[]) {
    const input = `spaces/${params[0]}/notes/${params[1]}/edit`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: NoteEdit) => {
            noteResponse.value = { data: value};
            inputArticle.value = parseFromBodyString(value.article);
            inputVisibility.value = value.visibility;
          })
          .catch(() => {
            noteResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching your note, please reload the page' }};
          });
      },
      404: () => {
        noteResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Note not found' }};
      },
      500: () => {
        noteResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching your note, please reload the page' }};
      }
    };

    apiFetchAuthenticated({ input, statusActions });
  };

  function noChange(): boolean {
    if (noteResponse.value.data === undefined) {
      return true;
    } else if (tidy(inputArticle.value) !== '' && markdownArticleToHtmlArticle(inputArticle.value) !== noteResponse.value.data.article) {
      return false;
    } else if (inputVisibility.value !== noteResponse.value.data.visibility) {
      return false;
    }

    return true;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchNote() {
    if (noteResponse.value.data === undefined || noChange()) {
      return;
    }

    emit('update-errors', []);

    if (tidy(inputArticle.value) === '') {
      emit('update-errors', [{ id: 'article', message: 'Content is required' }]);

      return;
    }

    emit('update-status', 'pending');

    const input = `spaces/${route.params.spaceId}/notes/${route.params.noteId}`;

    const statusActions: StatusActions = {
      200: () => {
        emit('update-status', 'success');
      }
    }

    const body = new FormData();

    if (markdownArticleToHtmlArticle(inputArticle.value) !== noteResponse.value.data.article) {
      body.append('article', markdownArticleToHtmlArticle(inputArticle.value));
    }

    if (inputVisibility.value !== noteResponse.value.data.visibility) {
      body.append('visibility', inputVisibility.value);
    }

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>


<template>
  <section id="panel-notes" role="tabpanel" aria-labelledby="tab-notes">
    <header>
      <h2>Edit Note</h2>
    </header>

    <template v-if="noteResponse === null">
      <p role="status" class="visually-hidden" aria-live="polite">Please wait while the note information is fetched.</p>
                
      <progress max="100">Fetching note...</progress>
    </template>

    <template v-if="noteResponse.error !== undefined">
      <p>
        {{ noteResponse.error.body }}
      </p>
    </template>

    <template v-if="noteResponse.data !== undefined">
      <form @submit.prevent="patchNote" :action="`/api/spaces/${route.params.spaceId}/notes/${route.params.noteId}`" method="POST" novalidate>
        <fieldset>
          <legend class="visually-hidden">Edit Note</legend>

          <InputTextArea
            v-model="inputArticle"
            label="Content"
            name="article"
            id="article"
            :maxLength="512"
            :error="getError('article')"
            :isArticle="true"
            help="This is your note. Asterisks allow for *emphasis* and **strong text**." />

          <VisibilitySelect v-model="inputVisibility" />
        </fieldset>

        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
