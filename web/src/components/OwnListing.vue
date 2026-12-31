<template>
    <div class="container">
        <div class="book-info">
            <div class="book-field">
                <span class="author-heading">Title:</span>
                <span class="author-heading"> {{  props.book.title }}</span>
            </div>
            <div class="book-field">
            <span class="author-heading">Author: </span>
            <span class="author-heading"> {{  props.book?.author }}</span>
            </div>
            <div class="more-info-row">
                <div class="more-info-field">
                    <span class="author-heading">Genre: </span>
                    <span class="author-heading"> {{ props.book.genre }}</span>
                </div>
                <div class="more-info-field">
                    <span class="author-heading">Pages:</span>
                    <span class="author-heading"> {{  props.book.totalPages }}</span>
                </div>
            </div>
             <div class="more-info-row">
                    <button class="delete-btn" @click="deleteBook">Delete</button>
                </div>
    </div>
    </div>
</template>
<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useAuthStore  } from '../stores/AuthStore';
import { useBookStore } from '../stores/BookStore';
import { storeToRefs } from 'pinia';

const authStore = useAuthStore();
const bookStore = useBookStore();
const {loading, error } = storeToRefs(bookStore);
const props = defineProps({
    book: {
        type: Object,
        require: true,
    },
});

const deleteBook = async () => {
  await bookStore.deleteBook(props.book.id);
  await bookStore.myListings();
}

</script>
<style scoped>
.container {
    display: flex;
    width: 70%;
    flex-direction: column;
    height: auto;
    background-color: #8F7258;
    border-radius: 12px;
    padding-bottom: 30px;
}
.book-info {
    display: flex;
    flex-direction: column;
    gap: 40px;
    color: #ffffffff;
   
    margin-top: 60px;
}
.details-row {
    display: flex;
    flex-direction: row;
    gap: 30px;
}
.book-field {
    display: flex;
    background-color: #ffffffff;
    flex-direction: column;
    gap: 3px;
    width: 80;
    border-radius: 8px;
    padding-left: 12px;
    z-index: 0;
    
}
.author-heading {
    z-index: 1;
    color: #8F7258;
    font-size: 16px;
}
.more-info-row {
    display: flex;
    flex-direction: row;
    gap: 15px;
}
.more-info-row {
    padding-left: 12px;
    justify-content: center;
}
.more-info-field {
    display: flex;
    flex-direction: column;
    width: 80px;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: no-wrap;
    gap: 3px;
    padding: 4px 4px;
    border-radius: 8px;
    background-color: #ffffffff;
}
.delete-btn {
      display: flex;
    flex-direction: column;
    justify-content: center;
    width: 80px;
    height: 45px;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: no-wrap;
    gap: 3px;
    padding: 4px 4px;
    border-radius: 8px;
    background-color: #ff0000;
    border: 1px solid #ff0000;
    color: #ffffffff;
}
.delete-btn:hover {
    background-color: #8B0000;
    cursor: pointer;
}
</style>